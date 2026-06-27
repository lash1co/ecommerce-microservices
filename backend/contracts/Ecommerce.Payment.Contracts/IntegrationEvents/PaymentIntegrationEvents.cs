using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.Payment.Contracts.IntegrationEvents;

public sealed record PaymentSucceededIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid PaymentId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "payment.succeeded.v1";
    public override string EventType => EventName;
}

public sealed record PaymentFailedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid PaymentId,
    string Reason) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "payment.failed.v1";
    public override string EventType => EventName;
}
