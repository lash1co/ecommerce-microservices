using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Ecommerce.Identity.Infrastructure.Outbox;

internal sealed class OutboxPublisherWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OutboxOptions> options,
    ILogger<OutboxPublisherWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var delay = TimeSpan.FromSeconds(options.Value.PollingIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "The outbox polling cycle failed.");
            }

            await Task.Delay(delay, stoppingToken);
        }
    }

    private async Task PublishPendingMessagesAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityServiceDbContext>();
        var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOnUtc == null)
            .OrderBy(message => message.OccurredOnUtc)
            .Take(options.Value.BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await messageBus.PublishAsync(
                    message.Id,
                    message.Type,
                    message.Content,
                    cancellationToken);

                message.MarkAsProcessed(DateTimeOffset.UtcNow);
                logger.LogInformation("Published outbox message {MessageId} of type {EventType}.", message.Id, message.Type);
            }
            catch (Exception exception)
            {
                message.MarkAsFailed(exception.Message[..Math.Min(exception.Message.Length, 1000)], DateTimeOffset.UtcNow);
                logger.LogWarning(exception, "Could not publish outbox message {MessageId}.", message.Id);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
