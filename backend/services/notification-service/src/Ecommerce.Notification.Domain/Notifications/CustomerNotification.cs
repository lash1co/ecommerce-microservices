namespace Ecommerce.Notification.Domain.Notifications;

public sealed class CustomerNotification
{
    private CustomerNotification() { }
    public CustomerNotification(Guid id, Guid customerId, Guid orderId, string type, string title, string message, DateTimeOffset createdOnUtc)
    {
        if (id == Guid.Empty || customerId == Guid.Empty || orderId == Guid.Empty) throw new ArgumentException("Notification identifiers are required.");
        if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Notification content is required.");
        Id = id; CustomerId = customerId; OrderId = orderId; Type = type; Title = title; Message = message; CreatedOnUtc = createdOnUtc;
    }
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid OrderId { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public DateTimeOffset? ReadOnUtc { get; private set; }
    public void MarkAsRead(DateTimeOffset now) => ReadOnUtc ??= now;
}
