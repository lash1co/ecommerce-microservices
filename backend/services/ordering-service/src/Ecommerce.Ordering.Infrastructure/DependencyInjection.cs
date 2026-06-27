using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Infrastructure.Catalog;
using Ecommerce.Ordering.Infrastructure.Messaging;
using Ecommerce.Ordering.Infrastructure.Outbox;
using Ecommerce.Ordering.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Ecommerce.Ordering.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OrderingDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("OrderingDatabase")));
        services.Configure<OutboxOptions>(configuration.GetSection(OutboxOptions.SectionName));
        services.Configure<CatalogOptions>(configuration.GetSection(CatalogOptions.SectionName));
        services.AddRabbitMqMessaging(configuration);
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddHttpClient<ICatalogProductReader, CatalogProductReader>((provider, client) =>
            client.BaseAddress = new Uri(provider.GetRequiredService<IOptions<CatalogOptions>>().Value.BaseUrl))
            .AddStandardResilienceHandler(options => { options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(5); options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(2); options.Retry.MaxRetryAttempts = 2; });
        services.AddHostedService<OutboxPublisherWorker>();
        services.AddHostedService<OrderingSagaConsumer>();
        return services;
    }
}
