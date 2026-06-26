using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.Identity.Application.IntegrationEvents;

public sealed record UserRegisteredIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid UserId,
    string Email,
    string ConfirmationUrl) : IntegrationEvent(Id, OccurredOnUtc);
