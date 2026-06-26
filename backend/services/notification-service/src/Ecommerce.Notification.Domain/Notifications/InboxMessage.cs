namespace Ecommerce.Notification.Domain.Notifications;

public sealed class InboxMessage
{
    private InboxMessage()
    {
    }

    public InboxMessage(Guid id, string type, DateTimeOffset receivedOnUtc)
    {
        Id = id;
        Type = type;
        ReceivedOnUtc = receivedOnUtc;
    }

    public Guid Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public DateTimeOffset ReceivedOnUtc { get; private set; }
}
