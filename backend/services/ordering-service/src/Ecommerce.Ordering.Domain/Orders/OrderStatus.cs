namespace Ecommerce.Ordering.Domain.Orders;

public enum OrderStatus
{
    PendingStock,
    AwaitingPayment,
    PaymentConfirmed,
    Shipped,
    Delivered,
    Cancelled
}
