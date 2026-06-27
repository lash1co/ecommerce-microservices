using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.Inventory.Contracts.IntegrationEvents;

public sealed record StockReservedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "inventory.stock-reserved.v1";
    public override string EventType => EventName;
}

public sealed record StockReservationRejectedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    string Reason) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "inventory.stock-reservation-rejected.v1";
    public override string EventType => EventName;
}

public sealed record StockReleasedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "inventory.stock-released.v1";
    public override string EventType => EventName;
}

public sealed record StockCommittedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "inventory.stock-committed.v1";
    public override string EventType => EventName;
}
