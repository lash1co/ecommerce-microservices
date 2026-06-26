using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.BuildingBlocks.Abstractions.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Type { get; init; }

    public required string Content { get; init; }

    public DateTimeOffset OccurredOnUtc { get; init; }

    public DateTimeOffset? ProcessedOnUtc { get; private set; }

    public string? Error { get; private set; }

    public int Attempts { get; private set; }

    public DateTimeOffset? LastAttemptOnUtc { get; private set; }

    public static OutboxMessage FromEvent(IIntegrationEvent integrationEvent, string content)
    {
        return new OutboxMessage
        {
            Id = integrationEvent.Id,
            Type = integrationEvent.EventType,
            Content = content,
            OccurredOnUtc = integrationEvent.OccurredOnUtc
        };
    }

    public void MarkAsProcessed(DateTimeOffset processedOnUtc)
    {
        ProcessedOnUtc = processedOnUtc;
        LastAttemptOnUtc = processedOnUtc;
        Attempts++;
        Error = null;
    }

    public void MarkAsFailed(string error, DateTimeOffset attemptedOnUtc)
    {
        Error = error;
        LastAttemptOnUtc = attemptedOnUtc;
        Attempts++;
    }
}
