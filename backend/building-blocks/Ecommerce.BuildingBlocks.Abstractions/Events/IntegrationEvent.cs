namespace Ecommerce.BuildingBlocks.Abstractions.Events;

public abstract record IntegrationEvent(Guid Id, DateTimeOffset OccurredOnUtc) : IIntegrationEvent
{
    public string EventType => GetType().Name;
}
