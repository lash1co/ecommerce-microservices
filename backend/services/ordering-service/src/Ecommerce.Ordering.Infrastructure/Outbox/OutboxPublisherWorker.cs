using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Ordering.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Ecommerce.Ordering.Infrastructure.Outbox;

internal sealed class OutboxPublisherWorker(IServiceScopeFactory scopeFactory, IOptions<OutboxOptions> options, ILogger<OutboxPublisherWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await PublishAsync(stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception exception) { logger.LogError(exception, "Ordering outbox polling failed."); }
            await Task.Delay(TimeSpan.FromSeconds(options.Value.PollingIntervalSeconds), stoppingToken);
        }
    }

    private async Task PublishAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        var retryBefore = DateTimeOffset.UtcNow.AddSeconds(-options.Value.RetryIntervalSeconds);
        var messages = await db.OutboxMessages.Where(message => message.ProcessedOnUtc == null &&
                (message.LastAttemptOnUtc == null || message.LastAttemptOnUtc <= retryBefore))
            .OrderBy(message => message.OccurredOnUtc).Take(options.Value.BatchSize).ToListAsync(cancellationToken);
        foreach (var message in messages)
        {
            try { await bus.PublishAsync(message.Id, message.Type, message.Content, cancellationToken); message.MarkAsProcessed(DateTimeOffset.UtcNow); }
            catch (Exception exception) { message.MarkAsFailed(exception.Message[..Math.Min(1000, exception.Message.Length)], DateTimeOffset.UtcNow); logger.LogWarning(exception, "Ordering event {Id} was not published.", message.Id); }
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
