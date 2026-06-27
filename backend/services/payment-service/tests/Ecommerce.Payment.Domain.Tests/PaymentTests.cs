using Ecommerce.Payment.Domain.Payments;
using PaymentEntity = Ecommerce.Payment.Domain.Payments.Payment;
using Xunit;
namespace Ecommerce.Payment.Domain.Tests;
public sealed class PaymentTests
{
    [Fact]
    public void Pending_payment_can_succeed_once() { var value = Create(); Assert.True(value.Succeed(DateTimeOffset.UtcNow)); Assert.False(value.Succeed(DateTimeOffset.UtcNow)); Assert.Equal(PaymentStatus.Succeeded, value.Status); }
    [Fact]
    public void Failed_payment_keeps_reason() { var value = Create(); Assert.True(value.Fail("Declined", DateTimeOffset.UtcNow)); Assert.Equal("Declined", value.FailureReason); Assert.Equal(PaymentStatus.Failed, value.Status); }
    private static PaymentEntity Create() => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 10m, "USD", DateTimeOffset.UtcNow);
}
