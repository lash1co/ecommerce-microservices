using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Ecommerce.Review.Infrastructure.Persistence;
public static class ReviewDatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken token = default) { using var scope = services.CreateScope(); await scope.ServiceProvider.GetRequiredService<ReviewDbContext>().Database.MigrateAsync(token); }
}
