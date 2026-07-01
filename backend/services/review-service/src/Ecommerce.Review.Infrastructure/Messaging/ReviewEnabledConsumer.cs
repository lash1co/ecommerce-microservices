using System.Text.Json;
using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using Ecommerce.Review.Application.Reviews;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.Review.Infrastructure.Messaging;

internal sealed class ReviewEnabledConsumer(RabbitMqConnection connection, IOptions<RabbitMqOptions> options, IServiceScopeFactory scopes, ILogger<ReviewEnabledConsumer> logger) : BackgroundService
{
    private const string QueueName = "review.eligibility";
    private const string DeadLetterExchange = "ecommerce.events.dlx";
    private const string DeadLetterQueue = "review.eligibility.dlq";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbit = await connection.GetConnectionAsync(stoppingToken); await using var channel = await rabbit.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitMqRetryPolicy.DeclareAsync(channel, options.Value.ExchangeName, QueueName, [ReviewEnabledIntegrationEvent.EventName], stoppingToken);
        await channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Topic, true, false, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(DeadLetterQueue, true, false, false, cancellationToken: stoppingToken);
        await channel.QueueBindAsync(DeadLetterQueue, DeadLetterExchange, ReviewEnabledIntegrationEvent.EventName, cancellationToken: stoppingToken);
        var arguments = new Dictionary<string, object?> { ["x-dead-letter-exchange"] = DeadLetterExchange };
        await channel.QueueDeclareAsync(
            QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: arguments,
            cancellationToken: stoppingToken);
        await channel.QueueBindAsync(QueueName, options.Value.ExchangeName, ReviewEnabledIntegrationEvent.EventName, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(channel); consumer.ReceivedAsync += async (_, args) => await HandleAsync(channel, args, stoppingToken);
        var tag = await channel.BasicConsumeAsync(QueueName, false, consumer, stoppingToken);
        try { await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken); } catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { await channel.BasicCancelAsync(tag, false, CancellationToken.None); }
    }

    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken token)
    {
        try
        {
            var value = JsonSerializer.Deserialize<ReviewEnabledIntegrationEvent>(args.Body.Span, JsonOptions) ?? throw new JsonException("Empty ReviewEnabled event.");
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<ISender>().Send(new RegisterReviewEligibilityCommand(value.Id, value.EventType, value.OrderId, value.CustomerId, value.ProductIds), token);
            await channel.BasicAckAsync(args.DeliveryTag, false, token);
        }
        catch (JsonException exception) { logger.LogError(exception, "Malformed ReviewEnabled event moved to DLQ."); await RabbitMqRetryPolicy.DeadLetterAsync(channel, args, token); }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception exception) { logger.LogError(exception, "ReviewEnabled event failed; applying bounded retry policy."); await RabbitMqRetryPolicy.RetryOrDeadLetterAsync(channel, args, token); }
    }
}
