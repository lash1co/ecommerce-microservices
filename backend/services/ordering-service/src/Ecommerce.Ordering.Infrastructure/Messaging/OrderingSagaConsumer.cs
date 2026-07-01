using System.Text.Json;
using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Inventory.Contracts.IntegrationEvents;
using Ecommerce.Ordering.Application.Saga;
using Ecommerce.Payment.Contracts.IntegrationEvents;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.Ordering.Infrastructure.Messaging;

internal sealed class OrderingSagaConsumer(RabbitMqConnection connection, IOptions<RabbitMqOptions> options, IServiceScopeFactory scopes, ILogger<OrderingSagaConsumer> logger) : BackgroundService
{
    private const string QueueName = "ordering.saga";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly string[] EventNames = [StockReservedIntegrationEvent.EventName, StockReservationRejectedIntegrationEvent.EventName,
        PaymentSucceededIntegrationEvent.EventName, PaymentFailedIntegrationEvent.EventName, StockCommittedIntegrationEvent.EventName];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbit = await connection.GetConnectionAsync(stoppingToken);
        await using var channel = await rabbit.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitMqRetryPolicy.DeclareAsync(channel, options.Value.ExchangeName, QueueName, EventNames, stoppingToken);
        await channel.QueueDeclareAsync(QueueName, true, false, false, cancellationToken: stoppingToken);
        foreach (var name in EventNames) await channel.QueueBindAsync(QueueName, options.Value.ExchangeName, name, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, args) => await HandleAsync(channel, args, stoppingToken);
        var tag = await channel.BasicConsumeAsync(QueueName, false, consumer, stoppingToken);
        try { await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken); }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { await channel.BasicCancelAsync(tag, false, CancellationToken.None); }
    }

    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken cancellationToken)
    {
        try
        {
            var command = CreateCommand(args.BasicProperties.Type, args.Body.Span);
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<ISender>().Send(command, cancellationToken);
            await channel.BasicAckAsync(args.DeliveryTag, false, cancellationToken);
        }
        catch (JsonException exception) { logger.LogError(exception, "Malformed Saga event moved to DLQ."); await RabbitMqRetryPolicy.DeadLetterAsync(channel, args, cancellationToken); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
        catch (Exception exception) { logger.LogError(exception, "Saga event failed; applying bounded retry policy."); await RabbitMqRetryPolicy.RetryOrDeadLetterAsync(channel, args, cancellationToken); }
    }

    private static ProcessSagaEventCommand CreateCommand(string? type, ReadOnlySpan<byte> body) => type switch
    {
        StockReservedIntegrationEvent.EventName => Map(JsonSerializer.Deserialize<StockReservedIntegrationEvent>(body, JsonOptions)!),
        StockReservationRejectedIntegrationEvent.EventName => MapRejected(JsonSerializer.Deserialize<StockReservationRejectedIntegrationEvent>(body, JsonOptions)!),
        PaymentSucceededIntegrationEvent.EventName => Map(JsonSerializer.Deserialize<PaymentSucceededIntegrationEvent>(body, JsonOptions)!),
        PaymentFailedIntegrationEvent.EventName => MapFailed(JsonSerializer.Deserialize<PaymentFailedIntegrationEvent>(body, JsonOptions)!),
        StockCommittedIntegrationEvent.EventName => Map(JsonSerializer.Deserialize<StockCommittedIntegrationEvent>(body, JsonOptions)!),
        _ => throw new JsonException($"Unsupported event type {type}.")
    };
    private static ProcessSagaEventCommand Map(StockReservedIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, SagaEventKind.StockReserved);
    private static ProcessSagaEventCommand Map(PaymentSucceededIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, SagaEventKind.PaymentSucceeded);
    private static ProcessSagaEventCommand Map(StockCommittedIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, SagaEventKind.StockCommitted);
    private static ProcessSagaEventCommand MapRejected(StockReservationRejectedIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, SagaEventKind.StockRejected, value.Reason);
    private static ProcessSagaEventCommand MapFailed(PaymentFailedIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, SagaEventKind.PaymentFailed, value.Reason);
}
