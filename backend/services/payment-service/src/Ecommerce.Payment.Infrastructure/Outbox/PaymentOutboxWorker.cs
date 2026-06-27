using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Ecommerce.Payment.Infrastructure.Outbox;
internal sealed class PaymentOutboxWorker(IServiceScopeFactory scopes, ILogger<PaymentOutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await PublishAsync(stoppingToken); } catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; } catch (Exception exception) { logger.LogError(exception, "Payment outbox polling failed."); }
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
    private async Task PublishAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope(); var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>(); var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        var retry = DateTimeOffset.UtcNow.AddSeconds(-5); var messages = await db.OutboxMessages.Where(value => value.ProcessedOnUtc == null && (value.LastAttemptOnUtc == null || value.LastAttemptOnUtc <= retry)).OrderBy(value => value.OccurredOnUtc).Take(20).ToListAsync(cancellationToken);
        foreach (var value in messages) { try { await bus.PublishAsync(value.Id, value.Type, value.Content, cancellationToken); value.MarkAsProcessed(DateTimeOffset.UtcNow); } catch (Exception exception) { value.MarkAsFailed(exception.Message[..Math.Min(1000, exception.Message.Length)], DateTimeOffset.UtcNow); logger.LogWarning(exception, "Payment event {Id} was not published.", value.Id); } await db.SaveChangesAsync(cancellationToken); }
    }
}
