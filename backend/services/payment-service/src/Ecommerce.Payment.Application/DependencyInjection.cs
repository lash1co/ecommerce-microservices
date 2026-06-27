using Microsoft.Extensions.DependencyInjection;
namespace Ecommerce.Payment.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddPaymentApplication(this IServiceCollection services) { services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly)); return services; }
}
