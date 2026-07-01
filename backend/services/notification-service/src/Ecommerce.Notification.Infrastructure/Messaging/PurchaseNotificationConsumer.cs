using System.Globalization;
using System.Net;
using System.Text.Json;
using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Notification.Domain.Notifications;
using Ecommerce.Notification.Infrastructure.Persistence;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using Ecommerce.Review.Contracts.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.Notification.Infrastructure.Messaging;

internal sealed class PurchaseNotificationConsumer(RabbitMqConnection connection, IOptions<RabbitMqOptions> options, IServiceScopeFactory scopes, ILogger<PurchaseNotificationConsumer> logger) : BackgroundService
{
    private const string QueueName = "notification.purchase-status";
    private const string DeadLetterExchange = "ecommerce.events.dlx";
    private const string DeadLetterQueue = "notification.purchase-status.dlq";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly string[] EventNames = [OrderPaidIntegrationEvent.EventName, OrderCancelledIntegrationEvent.EventName, OrderShippedIntegrationEvent.EventName, OrderDeliveredIntegrationEvent.EventName, ReviewCreatedIntegrationEvent.EventName];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbit = await connection.GetConnectionAsync(stoppingToken); await using var channel = await rabbit.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitMqRetryPolicy.DeclareAsync(channel, options.Value.ExchangeName, QueueName, EventNames, stoppingToken);
        await channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Topic, true, false, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(DeadLetterQueue, true, false, false, cancellationToken: stoppingToken);
        foreach (var name in EventNames) await channel.QueueBindAsync(DeadLetterQueue, DeadLetterExchange, name, cancellationToken: stoppingToken);
        var arguments = new Dictionary<string, object?> { ["x-dead-letter-exchange"] = DeadLetterExchange };
        await channel.QueueDeclareAsync(QueueName, true, false, false, arguments: arguments, cancellationToken: stoppingToken);
        foreach (var name in EventNames) await channel.QueueBindAsync(QueueName, options.Value.ExchangeName, name, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken); var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, args) => await HandleAsync(channel, args, stoppingToken);
        var tag = await channel.BasicConsumeAsync(QueueName, false, consumer, stoppingToken);
        try { await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken); } catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { await channel.BasicCancelAsync(tag, false, CancellationToken.None); }
    }

    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken token)
    {
        try
        {
            var data = Map(args.BasicProperties.Type, args.Body.Span);
            await using var scope = scopes.CreateAsyncScope(); var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
            if (await db.InboxMessages.AnyAsync(value => value.Id == data.Id, token)) { await channel.BasicAckAsync(args.DeliveryTag, false, token); return; }
            var contact = await db.CustomerContacts.SingleOrDefaultAsync(value => value.CustomerId == data.CustomerId, token)
                ?? throw new InvalidOperationException($"Contact for customer {data.CustomerId} is not available yet.");
            db.InboxMessages.Add(new InboxMessage(data.Id, data.Type, DateTimeOffset.UtcNow));
            db.CustomerNotifications.Add(new CustomerNotification(data.Id, data.CustomerId, data.OrderId, data.Type, data.Title, data.Message, DateTimeOffset.UtcNow));
            db.EmailMessages.Add(new EmailMessage(data.Id, contact.Email, data.Title, data.HtmlBody, DateTimeOffset.UtcNow));
            await db.SaveChangesAsync(token); await channel.BasicAckAsync(args.DeliveryTag, false, token);
        }
        catch (JsonException exception) { logger.LogError(exception, "Malformed purchase event moved to DLQ."); await RabbitMqRetryPolicy.DeadLetterAsync(channel, args, token); }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception exception) { logger.LogError(exception, "Purchase notification failed; applying bounded retry policy."); await RabbitMqRetryPolicy.RetryOrDeadLetterAsync(channel, args, token); }
    }

    private static PurchaseData Map(string? type, ReadOnlySpan<byte> body) => type switch
    {
        OrderPaidIntegrationEvent.EventName => Paid(JsonSerializer.Deserialize<OrderPaidIntegrationEvent>(body, JsonOptions) ?? throw new JsonException()),
        OrderCancelledIntegrationEvent.EventName => Cancelled(JsonSerializer.Deserialize<OrderCancelledIntegrationEvent>(body, JsonOptions) ?? throw new JsonException()),
        OrderShippedIntegrationEvent.EventName => Shipped(JsonSerializer.Deserialize<OrderShippedIntegrationEvent>(body, JsonOptions) ?? throw new JsonException()),
        OrderDeliveredIntegrationEvent.EventName => Delivered(JsonSerializer.Deserialize<OrderDeliveredIntegrationEvent>(body, JsonOptions) ?? throw new JsonException()),
        ReviewCreatedIntegrationEvent.EventName => Reviewed(JsonSerializer.Deserialize<ReviewCreatedIntegrationEvent>(body, JsonOptions) ?? throw new JsonException()),
        _ => throw new JsonException($"Unsupported purchase event {type}.")
    };
    private static PurchaseData Paid(OrderPaidIntegrationEvent value)
    {
        var amount = value.Amount.ToString("0.00", CultureInfo.InvariantCulture);
        return new(value.Id, value.EventType, value.OrderId, value.CustomerId, "Pago confirmado", $"Confirmamos el pago de {amount} {value.Currency} para tu orden.", $"<h1>Pago confirmado</h1><p>Orden: {value.OrderId}</p><p>Total: {amount} {WebUtility.HtmlEncode(value.Currency)}</p>");
    }
    private static PurchaseData Cancelled(OrderCancelledIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, value.CustomerId, "Orden cancelada", value.Reason, $"<h1>Orden cancelada</h1><p>Orden: {value.OrderId}</p><p>{WebUtility.HtmlEncode(value.Reason)}</p>");
    private static PurchaseData Shipped(OrderShippedIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, value.CustomerId, "Tu pedido fue enviado", "Tu pedido ya está en camino.", $"<h1>Pedido enviado</h1><p>La orden {value.OrderId} ya está en camino.</p>");
    private static PurchaseData Delivered(OrderDeliveredIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, value.CustomerId, "Entrega confirmada", "Confirmamos la entrega. Ya puedes calificar tus productos.", $"<h1>Entrega confirmada</h1><p>La orden {value.OrderId} fue entregada. Ya puedes calificar tus productos.</p>");
    private static PurchaseData Reviewed(ReviewCreatedIntegrationEvent value) => new(value.Id, value.EventType, value.OrderId, value.CustomerId, "Gracias por tu reseña", $"Registramos tu calificación de {value.Rating} estrellas.", $"<h1>Gracias por tu reseña</h1><p>Registramos tu calificación de {value.Rating} estrellas para el producto {value.ProductId}.</p>");
    private sealed record PurchaseData(Guid Id, string Type, Guid OrderId, Guid CustomerId, string Title, string Message, string HtmlBody);
}
