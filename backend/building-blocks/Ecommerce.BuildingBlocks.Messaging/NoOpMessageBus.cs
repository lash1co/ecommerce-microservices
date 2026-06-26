using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.BuildingBlocks.Messaging;

public sealed class NoOpMessageBus : IMessageBus
{
    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        return Task.CompletedTask;
    }

    public Task PublishAsync(
        Guid messageId,
        string eventType,
        string content,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
