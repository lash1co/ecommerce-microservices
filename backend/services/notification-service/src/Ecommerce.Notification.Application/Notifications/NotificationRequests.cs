using MediatR;

namespace Ecommerce.Notification.Application.Notifications;

public sealed record ListNotificationsQuery(Guid CustomerId) : IRequest<IReadOnlyCollection<CustomerNotificationResponse>>;
public sealed record MarkNotificationReadCommand(Guid NotificationId, Guid CustomerId) : IRequest<CustomerNotificationResponse>;

internal sealed class ListNotificationsQueryHandler(INotificationRepository repository) : IRequestHandler<ListNotificationsQuery, IReadOnlyCollection<CustomerNotificationResponse>>
{
    public async Task<IReadOnlyCollection<CustomerNotificationResponse>> Handle(ListNotificationsQuery request, CancellationToken cancellationToken) =>
        (await repository.ListAsync(request.CustomerId, cancellationToken)).Select(Map).ToArray();
    internal static CustomerNotificationResponse Map(Domain.Notifications.CustomerNotification value) => new(value.Id, value.OrderId, value.Type, value.Title, value.Message, value.CreatedOnUtc, value.ReadOnUtc);
}

internal sealed class MarkNotificationReadCommandHandler(INotificationRepository repository) : IRequestHandler<MarkNotificationReadCommand, CustomerNotificationResponse>
{
    public async Task<CustomerNotificationResponse> Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var value = await repository.GetAsync(request.NotificationId, cancellationToken);
        if (value is null || value.CustomerId != request.CustomerId) throw new KeyNotFoundException("Notification was not found.");
        value.MarkAsRead(DateTimeOffset.UtcNow); await repository.SaveChangesAsync(cancellationToken); return ListNotificationsQueryHandler.Map(value);
    }
}
