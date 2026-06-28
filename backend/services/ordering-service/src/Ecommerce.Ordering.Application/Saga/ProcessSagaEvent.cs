using Ecommerce.BuildingBlocks.Abstractions.Events;
using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Application.Common;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using Ecommerce.Payment.Contracts.IntegrationEvents;
using MediatR;

namespace Ecommerce.Ordering.Application.Saga;

public enum SagaEventKind { StockReserved, StockRejected, PaymentSucceeded, PaymentFailed, StockCommitted }
public sealed record ProcessSagaEventCommand(
    Guid MessageId, string EventType, Guid OrderId, SagaEventKind Kind, string? Reason = null) : IRequest;

internal sealed class ProcessSagaEventCommandHandler(IOrderRepository repository) : IRequestHandler<ProcessSagaEventCommand>
{
    public async Task Handle(ProcessSagaEventCommand request, CancellationToken cancellationToken)
    {
        if (await repository.InboxContainsAsync(request.MessageId, cancellationToken)) return;
        var order = await repository.GetAsync(request.OrderId, cancellationToken)
            ?? throw new OrderNotFoundException($"Order {request.OrderId} was not found for the Saga event.");
        var now = DateTimeOffset.UtcNow;

        switch (request.Kind)
        {
            case SagaEventKind.StockReserved when order.MarkStockReserved(now):
                repository.AddOutbox(OutboxMessageFactory.Create(new PaymentRequestedIntegrationEvent(
                    Guid.NewGuid(), now, order.Id, order.CustomerId, order.Total, order.Currency)));
                break;
            case SagaEventKind.StockRejected when order.Cancel(request.Reason ?? "Stock was not available.", now):
                repository.AddOutbox(OutboxMessageFactory.Create(new OrderCancelledIntegrationEvent(
                    Guid.NewGuid(), now, order.Id, order.CustomerId, order.CancellationReason!)));
                break;
            case SagaEventKind.PaymentSucceeded when order.MarkPaymentSucceeded(now):
                repository.AddOutbox(OutboxMessageFactory.Create(new StockCommitRequestedIntegrationEvent(Guid.NewGuid(), now, order.Id)));
                repository.AddOutbox(OutboxMessageFactory.Create(new OrderPaidIntegrationEvent(
                    Guid.NewGuid(), now, order.Id, order.CustomerId, order.Total, order.Currency)));
                break;
            case SagaEventKind.PaymentFailed when order.Cancel(request.Reason ?? "Payment failed.", now):
                repository.AddOutbox(OutboxMessageFactory.Create(new StockReleaseRequestedIntegrationEvent(Guid.NewGuid(), now, order.Id)));
                repository.AddOutbox(OutboxMessageFactory.Create(new OrderCancelledIntegrationEvent(
                    Guid.NewGuid(), now, order.Id, order.CustomerId, order.CancellationReason!)));
                break;
            case SagaEventKind.StockCommitted when order.MarkShipped(now):
                repository.AddOutbox(OutboxMessageFactory.Create(new OrderShippedIntegrationEvent(
                    Guid.NewGuid(), now, order.Id, order.CustomerId)));
                break;
        }

        repository.AddInbox(new InboxMessage(request.MessageId, request.EventType, now));
        await repository.SaveChangesAsync(cancellationToken);
    }
}
