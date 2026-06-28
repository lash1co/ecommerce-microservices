using Microsoft.Extensions.DependencyInjection;
namespace Ecommerce.Review.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddReviewApplication(this IServiceCollection services) { services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly)); return services; }
}
