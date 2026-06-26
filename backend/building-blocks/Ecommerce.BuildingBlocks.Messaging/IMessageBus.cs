using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.BuildingBlocks.Messaging;

public interface IMessageBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;

    Task PublishAsync(
        Guid messageId,
        string eventType,
        string content,
        CancellationToken cancellationToken = default);
}
