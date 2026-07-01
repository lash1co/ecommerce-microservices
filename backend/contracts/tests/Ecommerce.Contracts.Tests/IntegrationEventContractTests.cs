using System.Text.Json;
using System.Text.Json.Nodes;
using Ecommerce.BuildingBlocks.Abstractions.Events;
using Ecommerce.Identity.Contracts.IntegrationEvents;
using Ecommerce.Inventory.Contracts.IntegrationEvents;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using Ecommerce.Payment.Contracts.IntegrationEvents;
using Ecommerce.Review.Contracts.IntegrationEvents;
using Xunit;

namespace Ecommerce.Contracts.Tests;

public sealed class IntegrationEventContractTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly Guid EventId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid OrderId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid CustomerId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly Guid EntityId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    private static readonly DateTimeOffset OccurredOnUtc = new(2026, 6, 30, 12, 0, 0, TimeSpan.Zero);

    public static TheoryData<IIntegrationEvent, string[]> Contracts => new()
    {
        { new UserRegisteredIntegrationEvent(EventId, OccurredOnUtc, CustomerId, "customer@example.test", "https://example.test/confirm"), Fields("id", "occurredOnUtc", "userId", "email", "confirmationUrl", "eventType") },
        { new StockReservationRequestedIntegrationEvent(EventId, OccurredOnUtc, OrderId, [new OrderLineContract(ProductId, 2)]), Fields("id", "occurredOnUtc", "orderId", "lines", "eventType") },
        { new PaymentRequestedIntegrationEvent(EventId, OccurredOnUtc, OrderId, CustomerId, 149.90m, "USD"), Fields("id", "occurredOnUtc", "orderId", "customerId", "amount", "currency", "eventType") },
        { new StockCommitRequestedIntegrationEvent(EventId, OccurredOnUtc, OrderId), Fields("id", "occurredOnUtc", "orderId", "eventType") },
        { new StockReleaseRequestedIntegrationEvent(EventId, OccurredOnUtc, OrderId), Fields("id", "occurredOnUtc", "orderId", "eventType") },
        { new OrderPaidIntegrationEvent(EventId, OccurredOnUtc, OrderId, CustomerId, 149.90m, "USD"), Fields("id", "occurredOnUtc", "orderId", "customerId", "amount", "currency", "eventType") },
        { new OrderCancelledIntegrationEvent(EventId, OccurredOnUtc, OrderId, CustomerId, "Payment declined"), Fields("id", "occurredOnUtc", "orderId", "customerId", "reason", "eventType") },
        { new OrderShippedIntegrationEvent(EventId, OccurredOnUtc, OrderId, CustomerId), Fields("id", "occurredOnUtc", "orderId", "customerId", "eventType") },
        { new OrderDeliveredIntegrationEvent(EventId, OccurredOnUtc, OrderId, CustomerId), Fields("id", "occurredOnUtc", "orderId", "customerId", "eventType") },
        { new ReviewEnabledIntegrationEvent(EventId, OccurredOnUtc, OrderId, CustomerId, [ProductId]), Fields("id", "occurredOnUtc", "orderId", "customerId", "productIds", "eventType") },
        { new StockReservedIntegrationEvent(EventId, OccurredOnUtc, OrderId), Fields("id", "occurredOnUtc", "orderId", "eventType") },
        { new StockReservationRejectedIntegrationEvent(EventId, OccurredOnUtc, OrderId, "Insufficient stock"), Fields("id", "occurredOnUtc", "orderId", "reason", "eventType") },
        { new StockReleasedIntegrationEvent(EventId, OccurredOnUtc, OrderId), Fields("id", "occurredOnUtc", "orderId", "eventType") },
        { new StockCommittedIntegrationEvent(EventId, OccurredOnUtc, OrderId), Fields("id", "occurredOnUtc", "orderId", "eventType") },
        { new PaymentSucceededIntegrationEvent(EventId, OccurredOnUtc, OrderId, EntityId), Fields("id", "occurredOnUtc", "orderId", "paymentId", "eventType") },
        { new PaymentFailedIntegrationEvent(EventId, OccurredOnUtc, OrderId, EntityId, "Card declined"), Fields("id", "occurredOnUtc", "orderId", "paymentId", "reason", "eventType") },
        { new ReviewCreatedIntegrationEvent(EventId, OccurredOnUtc, EntityId, OrderId, ProductId, CustomerId, 5), Fields("id", "occurredOnUtc", "reviewId", "orderId", "productId", "customerId", "rating", "eventType") },
    };

    [Theory]
    [MemberData(nameof(Contracts))]
    public void V1_contract_has_stable_routing_name_and_json_shape(
        IIntegrationEvent integrationEvent,
        string[] expectedProperties)
    {
        var json = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), JsonOptions);
        using var document = JsonDocument.Parse(json);
        var actualProperties = document.RootElement.EnumerateObject()
            .Select(property => property.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.EndsWith(".v1", integrationEvent.EventType, StringComparison.Ordinal);
        Assert.Equal(expectedProperties.Order(StringComparer.Ordinal), actualProperties);
        Assert.Equal(integrationEvent.EventType, document.RootElement.GetProperty("eventType").GetString());
    }

    [Theory]
    [MemberData(nameof(Contracts))]
    public void Producer_payload_can_be_deserialized_by_consumer(
        IIntegrationEvent integrationEvent,
        string[] _)
    {
        var json = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), JsonOptions);
        var consumed = Assert.IsAssignableFrom<IIntegrationEvent>(
            JsonSerializer.Deserialize(json, integrationEvent.GetType(), JsonOptions));
        var consumedJson = JsonSerializer.Serialize(consumed, consumed.GetType(), JsonOptions);

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(json), JsonNode.Parse(consumedJson)));
    }

    [Fact]
    public void Routing_names_are_unique()
    {
        var names = new[]
        {
            UserRegisteredIntegrationEvent.EventName,
            StockReservationRequestedIntegrationEvent.EventName,
            PaymentRequestedIntegrationEvent.EventName,
            StockCommitRequestedIntegrationEvent.EventName,
            StockReleaseRequestedIntegrationEvent.EventName,
            OrderPaidIntegrationEvent.EventName,
            OrderCancelledIntegrationEvent.EventName,
            OrderShippedIntegrationEvent.EventName,
            OrderDeliveredIntegrationEvent.EventName,
            ReviewEnabledIntegrationEvent.EventName,
            StockReservedIntegrationEvent.EventName,
            StockReservationRejectedIntegrationEvent.EventName,
            StockReleasedIntegrationEvent.EventName,
            StockCommittedIntegrationEvent.EventName,
            PaymentSucceededIntegrationEvent.EventName,
            PaymentFailedIntegrationEvent.EventName,
            ReviewCreatedIntegrationEvent.EventName,
        };

        Assert.Equal(names.Length, names.Distinct(StringComparer.Ordinal).Count());
    }

    private static string[] Fields(params string[] names) => names;
}
