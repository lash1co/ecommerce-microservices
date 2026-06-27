using Ecommerce.Ordering.Domain.Orders;

namespace Ecommerce.Ordering.Application.Orders;

public sealed record OrderItemResponse(Guid ProductId, string Title, decimal UnitPrice, int Quantity, decimal LineTotal);
public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string Currency,
    decimal Total,
    OrderStatus Status,
    string? CancellationReason,
    DateTimeOffset CreatedOnUtc,
    DateTimeOffset UpdatedOnUtc,
    DateTimeOffset? DeliveredOnUtc,
    IReadOnlyCollection<OrderItemResponse> Items);

internal static class OrderMapper
{
    public static OrderResponse ToResponse(Order order) => new(
        order.Id, order.CustomerId, order.Currency, order.Total, order.Status,
        order.CancellationReason, order.CreatedOnUtc, order.UpdatedOnUtc, order.DeliveredOnUtc,
        order.Items.Select(item => new OrderItemResponse(
            item.ProductId, item.Title, item.UnitPrice, item.Quantity, item.LineTotal)).ToArray());
}
