namespace Ecommerce.BuildingBlocks.Abstractions.Events;

public interface IIntegrationEvent
{
    Guid Id { get; }

    DateTimeOffset OccurredOnUtc { get; }

    string EventType { get; }
}
