using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ecommerce.Inventory.Infrastructure.Persistence;

public sealed class InventoryDbContextFactory : IDesignTimeDbContextFactory<InventoryDbContext>
{
    public InventoryDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseSqlServer(
                "Server=localhost,1433;Database=Ecommerce.Inventory;User Id=sa;" +
                "Password=Your_strong_password123!;Encrypt=False;TrustServerCertificate=True")
            .Options;

        return new InventoryDbContext(options);
    }
}
