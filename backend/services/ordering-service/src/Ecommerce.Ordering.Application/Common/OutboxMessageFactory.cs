using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Events;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;

namespace Ecommerce.Ordering.Application.Common;

internal static class OutboxMessageFactory
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    public static OutboxMessage Create(IIntegrationEvent integrationEvent) => OutboxMessage.FromEvent(
        integrationEvent,
        JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), Options));
}
