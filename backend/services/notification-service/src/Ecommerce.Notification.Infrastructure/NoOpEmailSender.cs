using Ecommerce.Notification.Application.Email;

namespace Ecommerce.Notification.Infrastructure;

internal sealed class NoOpEmailSender : IEmailSender
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
