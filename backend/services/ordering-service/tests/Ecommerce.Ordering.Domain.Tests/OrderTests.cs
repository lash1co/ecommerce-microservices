using Ecommerce.Ordering.Domain.Common;
using Ecommerce.Ordering.Domain.Orders;
using Xunit;

namespace Ecommerce.Ordering.Domain.Tests;
public sealed class OrderTests
{
    [Fact]
    public void Checkout_flow_reaches_delivered()
    {
        var order = Create(); var now = DateTimeOffset.UtcNow;
        Assert.True(order.MarkStockReserved(now)); Assert.True(order.MarkPaymentSucceeded(now)); Assert.True(order.MarkShipped(now)); Assert.True(order.ConfirmDelivery(now)); Assert.Equal(OrderStatus.Delivered, order.Status);
    }
    [Fact]
    public void Delivery_before_shipping_is_rejected() => Assert.Throws<OrderingDomainException>(() => Create().ConfirmDelivery(DateTimeOffset.UtcNow));
    [Fact]
    public void Payment_failure_cancels_order() { var order = Create(); order.MarkStockReserved(DateTimeOffset.UtcNow); Assert.True(order.Cancel("declined", DateTimeOffset.UtcNow)); Assert.Equal(OrderStatus.Cancelled, order.Status); }
    [Fact]
    public void Total_uses_immutable_checkout_prices() => Assert.Equal(25m, Create().Total);
    private static Order Create() => new(Guid.NewGuid(), Guid.NewGuid(), "USD", [(Guid.NewGuid(), "Product", 12.5m, 2)], DateTimeOffset.UtcNow);
}
