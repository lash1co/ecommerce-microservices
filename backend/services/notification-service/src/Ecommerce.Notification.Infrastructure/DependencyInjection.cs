using Ecommerce.Notification.Application.Email;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Notification.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IEmailSender, NoOpEmailSender>();

        return services;
    }
}
