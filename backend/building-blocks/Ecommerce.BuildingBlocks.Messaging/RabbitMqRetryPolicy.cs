using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.BuildingBlocks.Messaging;

public static class RabbitMqRetryPolicy
{
    public const int MaxRetryAttempts = 3;
    public const int RetryDelayMilliseconds = 3000;
    public const string DeadLetterExchange = "ecommerce.events.dlx";
    private const string RetryHeader = "x-retry-count";

    public static async Task DeclareAsync(
        IChannel channel,
        string mainExchange,
        string queueName,
        IReadOnlyCollection<string> routingKeys,
        CancellationToken cancellationToken)
    {
        var retryExchange = $"{mainExchange}.retry";
        var retryQueue = $"{queueName}.retry";
        var deadLetterQueue = $"{queueName}.dlq";

        await channel.ExchangeDeclareAsync(mainExchange, ExchangeType.Topic, true, false, cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync(retryExchange, ExchangeType.Topic, true, false, cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Topic, true, false, cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(retryQueue, true, false, false, new Dictionary<string, object?>
        {
            ["x-message-ttl"] = RetryDelayMilliseconds,
            ["x-dead-letter-exchange"] = mainExchange,
        }, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(deadLetterQueue, true, false, false, cancellationToken: cancellationToken);

        foreach (var routingKey in routingKeys)
        {
            await channel.QueueBindAsync(retryQueue, retryExchange, routingKey, cancellationToken: cancellationToken);
            await channel.QueueBindAsync(deadLetterQueue, DeadLetterExchange, routingKey, cancellationToken: cancellationToken);
        }
    }

    public static Task RetryOrDeadLetterAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        CancellationToken cancellationToken)
    {
        var retryCount = GetRetryCount(delivery.BasicProperties) + 1;
        var exchange = retryCount > MaxRetryAttempts
            ? DeadLetterExchange
            : $"{delivery.Exchange}.retry";

        return RepublishAndAcknowledgeAsync(channel, delivery, exchange, retryCount, cancellationToken);
    }

    public static Task DeadLetterAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        CancellationToken cancellationToken) =>
        RepublishAndAcknowledgeAsync(
            channel,
            delivery,
            DeadLetterExchange,
            GetRetryCount(delivery.BasicProperties),
            cancellationToken);

    public static int GetRetryCount(IReadOnlyBasicProperties properties)
    {
        if (properties.Headers is null ||
            !properties.Headers.TryGetValue(RetryHeader, out var value) ||
            value is null)
        {
            return 0;
        }

        return value switch
        {
            byte number => number,
            short number => number,
            int number => number,
            long number => checked((int)number),
            byte[] bytes when int.TryParse(System.Text.Encoding.UTF8.GetString(bytes), out var number) => number,
            _ => 0,
        };
    }

    private static async Task RepublishAndAcknowledgeAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        string exchange,
        int retryCount,
        CancellationToken cancellationToken)
    {
        var source = delivery.BasicProperties;
        var headers = source.Headers is null
            ? new Dictionary<string, object?>()
            : source.Headers.ToDictionary(pair => pair.Key, pair => pair.Value);
        headers[RetryHeader] = retryCount;

        var properties = new BasicProperties
        {
            ContentType = source.ContentType,
            ContentEncoding = source.ContentEncoding,
            CorrelationId = source.CorrelationId,
            DeliveryMode = DeliveryModes.Persistent,
            Headers = headers,
            MessageId = source.MessageId,
            Timestamp = source.Timestamp,
            Type = source.Type,
        };

        await channel.BasicPublishAsync(
            exchange,
            delivery.RoutingKey,
            mandatory: true,
            basicProperties: properties,
            body: delivery.Body,
            cancellationToken: cancellationToken);
        await channel.BasicAckAsync(delivery.DeliveryTag, false, cancellationToken);
    }
}
