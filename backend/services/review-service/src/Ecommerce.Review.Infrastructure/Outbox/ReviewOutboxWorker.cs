using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Review.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Ecommerce.Review.Infrastructure.Outbox;

internal sealed class ReviewOutboxWorker(IServiceScopeFactory scopes, ILogger<ReviewOutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await PublishAsync(stoppingToken); } catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; } catch (Exception exception) { logger.LogError(exception, "Review outbox polling failed."); }
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
    private async Task PublishAsync(CancellationToken token)
    {
        await using var scope = scopes.CreateAsyncScope(); var db = scope.ServiceProvider.GetRequiredService<ReviewDbContext>(); var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        var retry = DateTimeOffset.UtcNow.AddSeconds(-5); var messages = await db.OutboxMessages.Where(value => value.ProcessedOnUtc == null && (value.LastAttemptOnUtc == null || value.LastAttemptOnUtc <= retry)).OrderBy(value => value.OccurredOnUtc).Take(20).ToListAsync(token);
        foreach (var value in messages)
        {
            try { await bus.PublishAsync(value.Id, value.Type, value.Content, token); value.MarkAsProcessed(DateTimeOffset.UtcNow); }
            catch (Exception exception) { value.MarkAsFailed(exception.Message[..Math.Min(1000, exception.Message.Length)], DateTimeOffset.UtcNow); logger.LogWarning(exception, "Review event {Id} was not published.", value.Id); }
            await db.SaveChangesAsync(token);
        }
    }
}
