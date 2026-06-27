namespace Ecommerce.BuildingBlocks.Abstractions.Inbox;

public sealed class InboxMessage
{
    private InboxMessage()
    {
    }

    public InboxMessage(Guid id, string type, DateTimeOffset processedOnUtc)
    {
        Id = id;
        Type = type;
        ProcessedOnUtc = processedOnUtc;
    }

    public Guid Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public DateTimeOffset ProcessedOnUtc { get; private set; }
}
