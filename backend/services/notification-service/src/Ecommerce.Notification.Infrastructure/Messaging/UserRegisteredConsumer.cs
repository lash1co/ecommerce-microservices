using System.Text.Encodings.Web;
using System.Text.Json;
using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Identity.Contracts.IntegrationEvents;
using Ecommerce.Notification.Domain.Notifications;
using Ecommerce.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ecommerce.Notification.Infrastructure.Messaging;

internal sealed class UserRegisteredConsumer(
    RabbitMqConnection connection,
    IOptions<RabbitMqOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<UserRegisteredConsumer> logger) : BackgroundService
{
    private const string QueueName = "notification.user-registered";
    private const string DeadLetterExchangeName = "ecommerce.events.dlx";
    private const string DeadLetterQueueName = "notification.user-registered.dlq";
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbitConnection = await connection.GetConnectionAsync(stoppingToken);
        await using var channel = await rabbitConnection.CreateChannelAsync(cancellationToken: stoppingToken);

        await DeclareTopologyAsync(channel, stoppingToken);
        await channel.BasicQosAsync(0, prefetchCount: 10, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            await HandleDeliveryAsync(channel, eventArgs, stoppingToken);
        };

        var consumerTag = await channel.BasicConsumeAsync(
            QueueName,
            autoAck: false,
            consumer,
            stoppingToken);

        logger.LogInformation("Consuming {EventType} events from queue {QueueName}.", UserRegisteredIntegrationEvent.EventName, QueueName);

        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            await channel.BasicCancelAsync(consumerTag, noWait: false, CancellationToken.None);
        }
    }

    private async Task HandleDeliveryAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        CancellationToken cancellationToken)
    {
        try
        {
            var integrationEvent = JsonSerializer.Deserialize<UserRegisteredIntegrationEvent>(delivery.Body.Span, SerializerOptions)
                ?? throw new JsonException("The user registration event is empty.");

            await StoreNotificationAsync(integrationEvent, cancellationToken);
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "A malformed user registration event was moved to the dead-letter queue.");
            await RabbitMqRetryPolicy.DeadLetterAsync(channel, delivery, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "User registration event failed; applying bounded retry policy.");
            await RabbitMqRetryPolicy.RetryOrDeadLetterAsync(channel, delivery, cancellationToken);
        }
    }

    private async Task StoreNotificationAsync(
        UserRegisteredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

        var contact = await dbContext.CustomerContacts.SingleOrDefaultAsync(
            value => value.CustomerId == integrationEvent.UserId,
            cancellationToken);
        if (contact is null)
        {
            dbContext.CustomerContacts.Add(new CustomerContact(
                integrationEvent.UserId,
                integrationEvent.Email,
                DateTimeOffset.UtcNow));
        }
        else
        {
            contact.UpdateEmail(integrationEvent.Email, DateTimeOffset.UtcNow);
        }

        if (await dbContext.InboxMessages.AnyAsync(message => message.Id == integrationEvent.Id, cancellationToken))
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Ignoring duplicate event {MessageId}.", integrationEvent.Id);
            return;
        }

        var encodedUrl = HtmlEncoder.Default.Encode(integrationEvent.ConfirmationUrl);
        var body = $"""
            <h1>Confirma tu cuenta</h1>
            <p>Tu cuenta de Ecommerce fue creada correctamente.</p>
            <p><a href="{encodedUrl}">Confirmar correo electrónico</a></p>
            <p>Si no solicitaste esta cuenta, puedes ignorar este mensaje.</p>
            """;

        dbContext.InboxMessages.Add(new InboxMessage(
            integrationEvent.Id,
            integrationEvent.EventType,
            DateTimeOffset.UtcNow));
        dbContext.EmailMessages.Add(new EmailMessage(
            integrationEvent.Id,
            integrationEvent.Email,
            "Confirma tu cuenta de Ecommerce",
            body,
            DateTimeOffset.UtcNow));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task DeclareTopologyAsync(IChannel channel, CancellationToken cancellationToken)
    {
        await RabbitMqRetryPolicy.DeclareAsync(
            channel,
            options.Value.ExchangeName,
            QueueName,
            [UserRegisteredIntegrationEvent.EventName],
            cancellationToken);
        await channel.ExchangeDeclareAsync(
            options.Value.ExchangeName,
            ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync(
            DeadLetterExchangeName,
            ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            DeadLetterQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);
        await channel.QueueBindAsync(
            DeadLetterQueueName,
            DeadLetterExchangeName,
            UserRegisteredIntegrationEvent.EventName,
            cancellationToken: cancellationToken);

        var queueArguments = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = DeadLetterExchangeName
        };

        await channel.QueueDeclareAsync(
            QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: queueArguments,
            cancellationToken: cancellationToken);
        await channel.QueueBindAsync(
            QueueName,
            options.Value.ExchangeName,
            UserRegisteredIntegrationEvent.EventName,
            cancellationToken: cancellationToken);
    }
}
