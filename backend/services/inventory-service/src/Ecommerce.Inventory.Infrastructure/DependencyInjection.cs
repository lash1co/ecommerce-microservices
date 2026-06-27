using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Infrastructure.Outbox;
using Ecommerce.Inventory.Infrastructure.Messaging;
using Ecommerce.Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<InventoryDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("InventoryDatabase"),
                sqlServer => sqlServer.EnableRetryOnFailure()));
        services.Configure<OutboxOptions>(configuration.GetSection(OutboxOptions.SectionName));
        services.AddRabbitMqMessaging(configuration);
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddHostedService<OutboxPublisherWorker>();
        services.AddHostedService<InventoryCommandConsumer>();
        return services;
    }
}
