using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.Review.Contracts.IntegrationEvents;

public sealed record ReviewCreatedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid ReviewId,
    Guid OrderId,
    Guid ProductId,
    Guid CustomerId,
    int Rating) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "review.created.v1";
    public override string EventType => EventName;
}
