using Ecommerce.Ordering.Domain.Common;

namespace Ecommerce.Ordering.Domain.Orders;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];
    private Order() { }

    public Order(
        Guid id,
        Guid customerId,
        string currency,
        IEnumerable<(Guid ProductId, string Title, decimal UnitPrice, int Quantity)> items,
        DateTimeOffset createdOnUtc)
    {
        if (id == Guid.Empty || customerId == Guid.Empty) throw new OrderingDomainException("Order and customer IDs are required.");
        if (currency.Trim().Length != 3) throw new OrderingDomainException("Currency must be an ISO code.");
        var materialized = items.ToArray();
        if (materialized.Length == 0) throw new OrderingDomainException("An order must contain at least one item.");
        if (materialized.Select(item => item.ProductId).Distinct().Count() != materialized.Length)
            throw new OrderingDomainException("An order cannot contain duplicate products.");

        Id = id;
        CustomerId = customerId;
        Currency = currency.Trim().ToUpperInvariant();
        CreatedOnUtc = createdOnUtc;
        UpdatedOnUtc = createdOnUtc;
        Status = OrderStatus.PendingStock;
        _items.AddRange(materialized.Select(item => new OrderItem(id, item.ProductId, item.Title, item.UnitPrice, item.Quantity)));
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public DateTimeOffset? DeliveredOnUtc { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal Total => _items.Sum(item => item.LineTotal);

    public bool MarkStockReserved(DateTimeOffset now)
    {
        if (Status != OrderStatus.PendingStock) return false;
        Status = OrderStatus.AwaitingPayment;
        UpdatedOnUtc = now;
        return true;
    }

    public bool Cancel(string reason, DateTimeOffset now)
    {
        if (Status is OrderStatus.Cancelled or OrderStatus.Shipped or OrderStatus.Delivered) return false;
        Status = OrderStatus.Cancelled;
        CancellationReason = string.IsNullOrWhiteSpace(reason) ? "Checkout was cancelled." : reason.Trim();
        UpdatedOnUtc = now;
        return true;
    }

    public bool MarkPaymentSucceeded(DateTimeOffset now)
    {
        if (Status != OrderStatus.AwaitingPayment) return false;
        Status = OrderStatus.PaymentConfirmed;
        UpdatedOnUtc = now;
        return true;
    }

    public bool MarkShipped(DateTimeOffset now)
    {
        if (Status != OrderStatus.PaymentConfirmed) return false;
        Status = OrderStatus.Shipped;
        UpdatedOnUtc = now;
        return true;
    }

    public bool ConfirmDelivery(DateTimeOffset now)
    {
        if (Status == OrderStatus.Delivered) return false;
        if (Status != OrderStatus.Shipped) throw new OrderingDomainException("Only a shipped order can be confirmed as delivered.");
        Status = OrderStatus.Delivered;
        DeliveredOnUtc = now;
        UpdatedOnUtc = now;
        return true;
    }
}
