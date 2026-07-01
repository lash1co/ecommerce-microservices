using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Inventory.Application.Reservations;
using Ecommerce.Inventory.Application.Common;
using Ecommerce.Inventory.Contracts.IntegrationEvents;
using Ecommerce.Inventory.Domain.Common;
using Ecommerce.Inventory.Infrastructure.Persistence;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.Inventory.Infrastructure.Messaging;

internal sealed class InventoryCommandConsumer(RabbitMqConnection connection, IOptions<RabbitMqOptions> options, IServiceScopeFactory scopes, ILogger<InventoryCommandConsumer> logger) : BackgroundService
{
    private const string QueueName = "inventory.commands";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly string[] EventNames = [StockReservationRequestedIntegrationEvent.EventName, StockCommitRequestedIntegrationEvent.EventName, StockReleaseRequestedIntegrationEvent.EventName];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbit = await connection.GetConnectionAsync(stoppingToken); await using var channel = await rabbit.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitMqRetryPolicy.DeclareAsync(channel, options.Value.ExchangeName, QueueName, EventNames, stoppingToken); await channel.QueueDeclareAsync(QueueName, true, false, false, cancellationToken: stoppingToken);
        foreach (var name in EventNames) await channel.QueueBindAsync(QueueName, options.Value.ExchangeName, name, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken); var consumer = new AsyncEventingBasicConsumer(channel); consumer.ReceivedAsync += async (_, args) => await HandleAsync(channel, args, stoppingToken); var tag = await channel.BasicConsumeAsync(QueueName, false, consumer, stoppingToken);
        try { await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken); } catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { await channel.BasicCancelAsync(tag, false, CancellationToken.None); }
    }

    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope(); var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
            var messageId = Guid.Parse(args.BasicProperties.MessageId!); if (await db.InboxMessages.AnyAsync(value => value.Id == messageId, cancellationToken)) { await channel.BasicAckAsync(args.DeliveryTag, false, cancellationToken); return; }
            try { await DispatchAsync(scope.ServiceProvider.GetRequiredService<ISender>(), args.BasicProperties.Type, args.Body, cancellationToken); }
            catch (Exception exception) when (
                args.BasicProperties.Type == StockReservationRequestedIntegrationEvent.EventName &&
                exception is InventoryDomainException or NotFoundException)
            {
                db.ChangeTracker.Clear();
                var request = JsonSerializer.Deserialize<StockReservationRequestedIntegrationEvent>(args.Body.Span, JsonOptions) ?? throw new JsonException();
                var rejected = new StockReservationRejectedIntegrationEvent(Guid.NewGuid(), DateTimeOffset.UtcNow, request.OrderId, exception.Message);
                db.OutboxMessages.Add(OutboxMessage.FromEvent(rejected, JsonSerializer.Serialize(rejected, JsonOptions)));
            }
            db.InboxMessages.Add(new InboxMessage(messageId, args.BasicProperties.Type ?? "unknown", DateTimeOffset.UtcNow)); await db.SaveChangesAsync(cancellationToken); await channel.BasicAckAsync(args.DeliveryTag, false, cancellationToken);
        }
        catch (Exception exception) when (exception is JsonException or FormatException) { logger.LogError(exception, "Malformed inventory command moved to DLQ."); await RabbitMqRetryPolicy.DeadLetterAsync(channel, args, cancellationToken); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { } catch (Exception exception) { logger.LogError(exception, "Inventory command failed; applying bounded retry policy."); await RabbitMqRetryPolicy.RetryOrDeadLetterAsync(channel, args, cancellationToken); }
    }

    private static async Task DispatchAsync(ISender sender, string? type, ReadOnlyMemory<byte> body, CancellationToken token)
    {
        switch (type)
        {
            case StockReservationRequestedIntegrationEvent.EventName:
                var reserve = JsonSerializer.Deserialize<StockReservationRequestedIntegrationEvent>(body.Span, JsonOptions) ?? throw new JsonException();
                await sender.Send(new ReserveStockCommand(reserve.OrderId, reserve.Lines.Select(line => new StockReservationLineRequest(line.ProductId, line.Quantity)).ToArray()), token); break;
            case StockCommitRequestedIntegrationEvent.EventName:
                var commit = JsonSerializer.Deserialize<StockCommitRequestedIntegrationEvent>(body.Span, JsonOptions) ?? throw new JsonException(); await sender.Send(new CommitStockCommand(commit.OrderId), token); break;
            case StockReleaseRequestedIntegrationEvent.EventName:
                var release = JsonSerializer.Deserialize<StockReleaseRequestedIntegrationEvent>(body.Span, JsonOptions) ?? throw new JsonException(); await sender.Send(new ReleaseStockCommand(release.OrderId), token); break;
            default: throw new JsonException($"Unsupported inventory command {type}.");
        }
    }
}
