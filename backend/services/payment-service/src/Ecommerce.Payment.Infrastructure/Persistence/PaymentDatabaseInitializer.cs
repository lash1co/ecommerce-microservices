using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Ecommerce.Payment.Infrastructure.Persistence;
public static class PaymentDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default) { using var scope = services.CreateScope(); await scope.ServiceProvider.GetRequiredService<PaymentDbContext>().Database.MigrateAsync(cancellationToken); }
}
