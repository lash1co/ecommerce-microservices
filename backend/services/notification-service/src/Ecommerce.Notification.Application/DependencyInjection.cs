using Microsoft.Extensions.DependencyInjection;
namespace Ecommerce.Notification.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddNotificationApplication(this IServiceCollection services) { services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly)); return services; }
}
