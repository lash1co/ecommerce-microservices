using Ecommerce.Notification.Domain.Notifications;

namespace Ecommerce.Notification.Application.Notifications;
public interface INotificationRepository
{
    Task<IReadOnlyCollection<CustomerNotification>> ListAsync(Guid customerId, CancellationToken cancellationToken);
    Task<CustomerNotification?> GetAsync(Guid notificationId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
