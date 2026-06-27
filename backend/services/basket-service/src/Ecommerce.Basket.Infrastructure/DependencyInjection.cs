using Ecommerce.Basket.Application.Abstractions;
using Ecommerce.Basket.Infrastructure.Catalog;
using Ecommerce.Basket.Infrastructure.Redis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Ecommerce.Basket.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBasketInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<CatalogOptions>(configuration.GetSection(CatalogOptions.SectionName));
        services.AddSingleton<IConnectionMultiplexer>(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<RedisOptions>>().Value;
            var options = ConfigurationOptions.Parse(settings.ConnectionString);
            options.AbortOnConnectFail = false;
            options.ClientName = "ecommerce-basket-service";
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddScoped<IBasketRepository, RedisBasketRepository>();
        services.AddHttpClient<ICatalogProductReader, CatalogProductReader>((serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<CatalogOptions>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        }).AddStandardResilienceHandler(options =>
        {
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(5);
            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(2);
            options.Retry.MaxRetryAttempts = 2;
        });

        return services;
    }
}
