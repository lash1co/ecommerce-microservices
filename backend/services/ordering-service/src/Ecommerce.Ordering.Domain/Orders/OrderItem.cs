using Ecommerce.Ordering.Domain.Common;

namespace Ecommerce.Ordering.Domain.Orders;

public sealed class OrderItem
{
    private OrderItem() { }

    internal OrderItem(Guid orderId, Guid productId, string title, decimal unitPrice, int quantity)
    {
        if (productId == Guid.Empty) throw new OrderingDomainException("Product ID is required.");
        if (string.IsNullOrWhiteSpace(title)) throw new OrderingDomainException("Product title is required.");
        if (unitPrice <= 0) throw new OrderingDomainException("Unit price must be positive.");
        if (quantity is < 1 or > 99) throw new OrderingDomainException("Quantity must be between 1 and 99.");
        OrderId = orderId;
        ProductId = productId;
        Title = title.Trim();
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;
}
