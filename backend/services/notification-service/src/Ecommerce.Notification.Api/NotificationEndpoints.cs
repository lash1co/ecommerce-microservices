using System.Security.Claims;
using Ecommerce.Notification.Application.Notifications;
using MediatR;

namespace Ecommerce.Notification.Api;
public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/notifications").RequireAuthorization();
        group.MapGet("/", async (ClaimsPrincipal user, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new ListNotificationsQuery(CustomerId(user)), token)));
        group.MapPost("/{notificationId:guid}/read", async (Guid notificationId, ClaimsPrincipal user, ISender sender, CancellationToken token) => Results.Ok(await sender.Send(new MarkNotificationReadCommand(notificationId, CustomerId(user)), token)));
        return endpoints;
    }
    private static Guid CustomerId(ClaimsPrincipal user) => Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : throw new UnauthorizedAccessException();
}
