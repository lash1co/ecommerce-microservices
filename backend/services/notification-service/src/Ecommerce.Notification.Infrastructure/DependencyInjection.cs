using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Notification.Application.Email;
using Ecommerce.Notification.Application.Notifications;
using Ecommerce.Notification.Infrastructure.Email;
using Ecommerce.Notification.Infrastructure.Messaging;
using Ecommerce.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Notification.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("NotificationDatabase")));
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.AddRabbitMqMessaging(configuration);
        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddHostedService<UserRegisteredConsumer>();
        services.AddHostedService<PurchaseNotificationConsumer>();
        services.AddHostedService<EmailDispatcherWorker>();

        return services;
    }
}
