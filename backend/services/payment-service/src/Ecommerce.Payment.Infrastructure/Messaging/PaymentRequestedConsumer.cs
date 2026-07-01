using System.Text.Json;
using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Ordering.Contracts.IntegrationEvents;
using Ecommerce.Payment.Application.Payments;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.Payment.Infrastructure.Messaging;
internal sealed class PaymentRequestedConsumer(RabbitMqConnection connection, IOptions<RabbitMqOptions> options, IServiceScopeFactory scopes, ILogger<PaymentRequestedConsumer> logger) : BackgroundService
{
    private const string QueueName = "payment.requests"; private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbit = await connection.GetConnectionAsync(stoppingToken); await using var channel = await rabbit.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitMqRetryPolicy.DeclareAsync(channel, options.Value.ExchangeName, QueueName, [PaymentRequestedIntegrationEvent.EventName], stoppingToken); await channel.QueueDeclareAsync(QueueName, true, false, false, cancellationToken: stoppingToken); await channel.QueueBindAsync(QueueName, options.Value.ExchangeName, PaymentRequestedIntegrationEvent.EventName, cancellationToken: stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(channel); consumer.ReceivedAsync += async (_, args) => await HandleAsync(channel, args, stoppingToken); var tag = await channel.BasicConsumeAsync(QueueName, false, consumer, stoppingToken);
        try { await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken); } catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { await channel.BasicCancelAsync(tag, false, CancellationToken.None); }
    }
    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs args, CancellationToken cancellationToken)
    {
        try { var value = JsonSerializer.Deserialize<PaymentRequestedIntegrationEvent>(args.Body.Span, JsonOptions) ?? throw new JsonException(); await using var scope = scopes.CreateAsyncScope(); await scope.ServiceProvider.GetRequiredService<ISender>().Send(new RegisterPaymentRequestCommand(value.Id, value.EventType, value.OrderId, value.CustomerId, value.Amount, value.Currency), cancellationToken); await channel.BasicAckAsync(args.DeliveryTag, false, cancellationToken); }
        catch (JsonException exception) { logger.LogError(exception, "Malformed payment request moved to DLQ."); await RabbitMqRetryPolicy.DeadLetterAsync(channel, args, cancellationToken); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { } catch (Exception exception) { logger.LogError(exception, "Payment request failed; applying bounded retry policy."); await RabbitMqRetryPolicy.RetryOrDeadLetterAsync(channel, args, cancellationToken); }
    }
}
