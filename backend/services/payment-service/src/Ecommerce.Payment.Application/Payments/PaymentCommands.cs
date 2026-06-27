using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Events;
using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Payment.Application.Abstractions;
using Ecommerce.Payment.Contracts.IntegrationEvents;
using Ecommerce.Payment.Domain.Payments;
using PaymentEntity = Ecommerce.Payment.Domain.Payments.Payment;
using MediatR;

namespace Ecommerce.Payment.Application.Payments;

public sealed record PaymentResponse(Guid Id, Guid OrderId, Guid CustomerId, decimal Amount, string Currency, PaymentStatus Status, string? FailureReason, DateTimeOffset UpdatedOnUtc);
public sealed record RegisterPaymentRequestCommand(Guid MessageId, string EventType, Guid OrderId, Guid CustomerId, decimal Amount, string Currency) : IRequest;
public sealed record CompletePaymentCommand(Guid OrderId, Guid CustomerId, bool Succeeded, string? FailureReason) : IRequest<PaymentResponse>;
public sealed record GetPaymentQuery(Guid OrderId, Guid CustomerId) : IRequest<PaymentResponse>;

internal sealed class RegisterPaymentRequestCommandHandler(IPaymentRepository repository) : IRequestHandler<RegisterPaymentRequestCommand>
{
    public async Task Handle(RegisterPaymentRequestCommand request, CancellationToken cancellationToken)
    {
        if (await repository.InboxContainsAsync(request.MessageId, cancellationToken)) return;
        var existing = await repository.GetByOrderAsync(request.OrderId, cancellationToken);
        if (existing is null) await repository.AddAsync(new PaymentEntity(Guid.NewGuid(), request.OrderId, request.CustomerId, request.Amount, request.Currency, DateTimeOffset.UtcNow), cancellationToken);
        else if (existing.CustomerId != request.CustomerId || existing.Amount != request.Amount || existing.Currency != request.Currency)
            throw new InvalidOperationException("The order already has a different payment request.");
        repository.AddInbox(new InboxMessage(request.MessageId, request.EventType, DateTimeOffset.UtcNow));
        await repository.SaveChangesAsync(cancellationToken);
    }
}

internal sealed class CompletePaymentCommandHandler(IPaymentRepository repository) : IRequestHandler<CompletePaymentCommand, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(CompletePaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await repository.GetByOrderAsync(request.OrderId, cancellationToken);
        if (payment is null || payment.CustomerId != request.CustomerId) throw new KeyNotFoundException("Payment was not found.");
        var now = DateTimeOffset.UtcNow;
        IIntegrationEvent? integrationEvent = null;
        if (request.Succeeded && payment.Succeed(now)) integrationEvent = new PaymentSucceededIntegrationEvent(Guid.NewGuid(), now, payment.OrderId, payment.Id);
        if (!request.Succeeded && payment.Fail(request.FailureReason ?? "Payment was declined.", now)) integrationEvent = new PaymentFailedIntegrationEvent(Guid.NewGuid(), now, payment.OrderId, payment.Id, payment.FailureReason!);
        if (integrationEvent is not null) { repository.AddOutbox(ToOutbox(integrationEvent)); await repository.SaveChangesAsync(cancellationToken); }
        return Map(payment);
    }
    private static OutboxMessage ToOutbox(IIntegrationEvent value) => OutboxMessage.FromEvent(value, JsonSerializer.Serialize(value, value.GetType(), new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    private static PaymentResponse Map(PaymentEntity value) => new(value.Id, value.OrderId, value.CustomerId, value.Amount, value.Currency, value.Status, value.FailureReason, value.UpdatedOnUtc);
}

internal sealed class GetPaymentQueryHandler(IPaymentRepository repository) : IRequestHandler<GetPaymentQuery, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        var value = await repository.GetByOrderAsync(request.OrderId, cancellationToken);
        if (value is null || value.CustomerId != request.CustomerId) throw new KeyNotFoundException("Payment was not found.");
        return new(value.Id, value.OrderId, value.CustomerId, value.Amount, value.Currency, value.Status, value.FailureReason, value.UpdatedOnUtc);
    }
}
