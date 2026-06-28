using Ecommerce.Notification.Domain.Notifications;
using Xunit;

namespace Ecommerce.Notification.Domain.Tests;
public sealed class NotificationTests
{
    [Fact] public void Contact_normalizes_email() => Assert.Equal("customer@example.com", new CustomerContact(Guid.NewGuid(), " Customer@Example.COM ", DateTimeOffset.UtcNow).Email);
    [Fact] public void Marking_notification_as_read_is_idempotent()
    {
        var value = new CustomerNotification(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "paid", "Paid", "Payment accepted", DateTimeOffset.UtcNow);
        var first = DateTimeOffset.UtcNow; value.MarkAsRead(first); value.MarkAsRead(first.AddHours(1)); Assert.Equal(first, value.ReadOnUtc);
    }
    [Fact] public void Failed_email_uses_exponential_backoff()
    {
        var now = DateTimeOffset.UtcNow; var value = new EmailMessage(Guid.NewGuid(), "customer@example.com", "Subject", "Body", now);
        value.MarkAsFailed("SMTP offline", now); Assert.Equal(now.AddSeconds(5), value.NextAttemptOnUtc);
        value.MarkAsFailed("SMTP offline", now); Assert.Equal(now.AddSeconds(10), value.NextAttemptOnUtc);
    }
}
