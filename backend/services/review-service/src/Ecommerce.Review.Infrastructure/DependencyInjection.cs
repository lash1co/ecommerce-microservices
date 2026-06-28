using Ecommerce.BuildingBlocks.Messaging;
using Ecommerce.Review.Application.Abstractions;
using Ecommerce.Review.Infrastructure.Messaging;
using Ecommerce.Review.Infrastructure.Outbox;
using Ecommerce.Review.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Review.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddReviewInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ReviewDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("ReviewDatabase")));
        services.AddRabbitMqMessaging(configuration); services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddHostedService<ReviewEnabledConsumer>(); services.AddHostedService<ReviewOutboxWorker>(); return services;
    }
}
