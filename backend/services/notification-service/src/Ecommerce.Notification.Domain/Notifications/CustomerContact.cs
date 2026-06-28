namespace Ecommerce.Notification.Domain.Notifications;

public sealed class CustomerContact
{
    private CustomerContact() { }
    public CustomerContact(Guid customerId, string email, DateTimeOffset updatedOnUtc)
    {
        if (customerId == Guid.Empty) throw new ArgumentException("Customer ID is required.", nameof(customerId));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) throw new ArgumentException("A valid email is required.", nameof(email));
        CustomerId = customerId; Email = email.Trim().ToLowerInvariant(); UpdatedOnUtc = updatedOnUtc;
    }
    public Guid CustomerId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public void UpdateEmail(string email, DateTimeOffset now) { Email = email.Trim().ToLowerInvariant(); UpdatedOnUtc = now; }
}
