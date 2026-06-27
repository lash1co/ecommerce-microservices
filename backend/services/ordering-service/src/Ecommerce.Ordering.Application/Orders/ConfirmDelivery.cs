using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Application.Common;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using MediatR;

namespace Ecommerce.Ordering.Application.Orders;

public sealed record ConfirmDeliveryCommand(Guid OrderId, Guid CustomerId) : IRequest<OrderResponse>;

internal sealed class ConfirmDeliveryCommandHandler(IOrderRepository repository)
    : IRequestHandler<ConfirmDeliveryCommand, OrderResponse>
{
    public async Task<OrderResponse> Handle(ConfirmDeliveryCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetAsync(request.OrderId, cancellationToken);
        if (order is null || order.CustomerId != request.CustomerId) throw new OrderNotFoundException("Order was not found.");
        var now = DateTimeOffset.UtcNow;
        if (order.ConfirmDelivery(now))
        {
            repository.AddOutbox(OutboxMessageFactory.Create(new OrderDeliveredIntegrationEvent(Guid.NewGuid(), now, order.Id, order.CustomerId)));
            repository.AddOutbox(OutboxMessageFactory.Create(new ReviewEnabledIntegrationEvent(
                Guid.NewGuid(), now, order.Id, order.CustomerId, order.Items.Select(item => item.ProductId).ToArray())));
            await repository.SaveChangesAsync(cancellationToken);
        }
        return OrderMapper.ToResponse(order);
    }
}
