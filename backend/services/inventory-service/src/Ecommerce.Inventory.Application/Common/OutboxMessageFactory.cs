using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Events;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;

namespace Ecommerce.Inventory.Application.Common;

internal static class OutboxMessageFactory
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public static OutboxMessage Create(IIntegrationEvent integrationEvent)
    {
        return OutboxMessage.FromEvent(
            integrationEvent,
            JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), SerializerOptions));
    }
}
