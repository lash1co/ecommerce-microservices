namespace Ecommerce.Payment.Domain.Payments;

public sealed class Payment
{
    private Payment() { }
    public Payment(Guid id, Guid orderId, Guid customerId, decimal amount, string currency, DateTimeOffset createdOnUtc)
    {
        if (id == Guid.Empty || orderId == Guid.Empty || customerId == Guid.Empty) throw new ArgumentException("Payment, order and customer IDs are required.");
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (currency.Trim().Length != 3) throw new ArgumentException("Currency must be an ISO code.", nameof(currency));
        Id = id; OrderId = orderId; CustomerId = customerId; Amount = amount; Currency = currency.Trim().ToUpperInvariant();
        Status = PaymentStatus.Pending; CreatedOnUtc = createdOnUtc; UpdatedOnUtc = createdOnUtc;
    }
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public PaymentStatus Status { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public bool Succeed(DateTimeOffset now) { if (Status != PaymentStatus.Pending) return false; Status = PaymentStatus.Succeeded; UpdatedOnUtc = now; return true; }
    public bool Fail(string reason, DateTimeOffset now) { if (Status != PaymentStatus.Pending) return false; Status = PaymentStatus.Failed; FailureReason = string.IsNullOrWhiteSpace(reason) ? "Payment was declined." : reason.Trim(); UpdatedOnUtc = now; return true; }
}
