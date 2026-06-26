using Ecommerce.BuildingBlocks.Abstractions.Events;

namespace Ecommerce.BuildingBlocks.Messaging;

public interface IMessageBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;
}
