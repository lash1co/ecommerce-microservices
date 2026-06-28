namespace Ecommerce.Notification.Application.Notifications;
public sealed record CustomerNotificationResponse(Guid Id, Guid OrderId, string Type, string Title, string Message, DateTimeOffset CreatedOnUtc, DateTimeOffset? ReadOnUtc);
