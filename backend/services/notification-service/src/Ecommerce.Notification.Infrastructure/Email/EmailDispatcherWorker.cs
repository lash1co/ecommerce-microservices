using Ecommerce.Notification.Application.Email;
using Ecommerce.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Ecommerce.Notification.Infrastructure.Email;

internal sealed class EmailDispatcherWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<EmailDispatcherWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendPendingEmailsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "The email dispatch cycle failed.");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task SendPendingEmailsAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var now = DateTimeOffset.UtcNow;

        var messages = await dbContext.EmailMessages
            .Where(message => message.SentOnUtc == null && message.NextAttemptOnUtc <= now)
            .OrderBy(message => message.CreatedOnUtc)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await emailSender.SendAsync(
                    message.Recipient,
                    message.Subject,
                    message.HtmlBody,
                    cancellationToken);
                message.MarkAsSent(DateTimeOffset.UtcNow);
                logger.LogInformation("Sent email notification {MessageId} to {Recipient}.", message.Id, message.Recipient);
            }
            catch (Exception exception)
            {
                message.MarkAsFailed(exception.Message[..Math.Min(exception.Message.Length, 1000)], DateTimeOffset.UtcNow);
                logger.LogWarning(exception, "Could not send email notification {MessageId}.", message.Id);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
