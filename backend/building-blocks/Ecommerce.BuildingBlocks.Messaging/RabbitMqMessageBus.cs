using System.Text;
using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Events;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Ecommerce.BuildingBlocks.Messaging;

public sealed class RabbitMqMessageBus(
    RabbitMqConnection connection,
    IOptions<RabbitMqOptions> options) : IMessageBus
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        var content = JsonSerializer.Serialize(integrationEvent, SerializerOptions);
        return PublishAsync(integrationEvent.Id, integrationEvent.EventType, content, cancellationToken);
    }

    public async Task PublishAsync(
        Guid messageId,
        string eventType,
        string content,
        CancellationToken cancellationToken = default)
    {
        var rabbitConnection = await connection.GetConnectionAsync(cancellationToken);
        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using var channel = await rabbitConnection.CreateChannelAsync(channelOptions, cancellationToken);
        await channel.ExchangeDeclareAsync(
            options.Value.ExchangeName,
            ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        var properties = new BasicProperties
        {
            MessageId = messageId.ToString(),
            Type = eventType,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        };

        await channel.BasicPublishAsync(
            options.Value.ExchangeName,
            eventType,
            mandatory: true,
            basicProperties: properties,
            body: Encoding.UTF8.GetBytes(content),
            cancellationToken: cancellationToken);
    }
}
