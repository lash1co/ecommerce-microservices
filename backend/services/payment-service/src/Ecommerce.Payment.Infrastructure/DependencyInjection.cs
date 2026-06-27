using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Payment.Application.Abstractions;
using Ecommerce.Payment.Infrastructure.Messaging;
using Ecommerce.Payment.Infrastructure.Outbox;
using Ecommerce.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Payment.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddPaymentInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PaymentDbContext>(options => options.UseMySQL(configuration.GetConnectionString("PaymentDatabase")!)); services.AddRabbitMqMessaging(configuration);
        services.AddScoped<IPaymentRepository, PaymentRepository>(); services.AddHostedService<PaymentRequestedConsumer>(); services.AddHostedService<PaymentOutboxWorker>(); return services;
    }
}
