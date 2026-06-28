using Ecommerce.Notification.Application.Notifications;
using Ecommerce.Notification.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Notification.Infrastructure.Persistence;
internal sealed class NotificationRepository(NotificationDbContext db) : INotificationRepository
{
    public async Task<IReadOnlyCollection<CustomerNotification>> ListAsync(Guid customerId, CancellationToken token) =>
        await db.CustomerNotifications.AsNoTracking().Where(value => value.CustomerId == customerId).OrderByDescending(value => value.CreatedOnUtc).Take(100).ToArrayAsync(token);
    public Task<CustomerNotification?> GetAsync(Guid notificationId, CancellationToken token) => db.CustomerNotifications.SingleOrDefaultAsync(value => value.Id == notificationId, token);
    public Task SaveChangesAsync(CancellationToken token) => db.SaveChangesAsync(token);
}
