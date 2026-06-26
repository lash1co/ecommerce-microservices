using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.Identity.Contracts.IntegrationEvents;

public sealed record UserRegisteredIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid UserId,
    string Email,
    string ConfirmationUrl) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "identity.user-registered.v1";

    public override string EventType => EventName;
}
