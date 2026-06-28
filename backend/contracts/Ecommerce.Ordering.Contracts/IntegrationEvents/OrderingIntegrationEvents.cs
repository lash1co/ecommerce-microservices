using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.Ordering.Contracts.IntegrationEvents;

public sealed record OrderLineContract(Guid ProductId, int Quantity);

public sealed record StockReservationRequestedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    IReadOnlyCollection<OrderLineContract> Lines) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.stock-reservation-requested.v1";
    public override string EventType => EventName;
}

public sealed record PaymentRequestedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId,
    decimal Amount,
    string Currency) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.payment-requested.v1";
    public override string EventType => EventName;
}

public sealed record StockCommitRequestedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.stock-commit-requested.v1";
    public override string EventType => EventName;
}

public sealed record StockReleaseRequestedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.stock-release-requested.v1";
    public override string EventType => EventName;
}

public sealed record OrderPaidIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId,
    decimal Amount,
    string Currency) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.order-paid.v1";
    public override string EventType => EventName;
}

public sealed record OrderCancelledIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId,
    string Reason) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.order-cancelled.v1";
    public override string EventType => EventName;
}

public sealed record OrderShippedIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.order-shipped.v1";
    public override string EventType => EventName;
}

public sealed record OrderDeliveredIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.order-delivered.v1";
    public override string EventType => EventName;
}

public sealed record ReviewEnabledIntegrationEvent(
    Guid Id,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId,
    IReadOnlyCollection<Guid> ProductIds) : IntegrationEvent(Id, OccurredOnUtc)
{
    public const string EventName = "ordering.review-enabled.v1";
    public override string EventType => EventName;
}
