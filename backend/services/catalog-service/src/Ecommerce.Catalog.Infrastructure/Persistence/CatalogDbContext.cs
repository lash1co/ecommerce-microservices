using Ecommerce.Catalog.Domain.Categories;
using Ecommerce.Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Catalog.Infrastructure.Persistence;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).HasMaxLength(120).IsRequired();
            entity.Property(category => category.Slug).HasMaxLength(140).IsRequired();
            entity.HasIndex(category => category.Slug).IsUnique();
        });

        builder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Sku).HasMaxLength(80).IsRequired();
            entity.Property(product => product.Title).HasMaxLength(200).IsRequired();
            entity.Property(product => product.Description).HasMaxLength(4000).IsRequired();
            entity.Property(product => product.Price).HasPrecision(18, 2).IsRequired();
            entity.Property(product => product.Currency).HasMaxLength(3).IsRequired();
            entity.Property(product => product.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.HasIndex(product => product.Sku).IsUnique();
            entity.HasIndex(product => new { product.Status, product.CategoryId });
            entity.HasOne<Category>()
                .WithMany()
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(product => product.Images)
                .WithOne()
                .HasForeignKey(image => image.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(product => product.Images)
                .HasField("_images")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        builder.Entity<ProductImage>(entity =>
        {
            entity.ToTable("ProductImages");
            entity.HasKey(image => image.Id);
            entity.Property(image => image.Url).HasMaxLength(1000).IsRequired();
            entity.Property(image => image.AltText).HasMaxLength(300).IsRequired();
            entity.HasIndex(image => new { image.ProductId, image.DisplayOrder }).IsUnique();
        });
    }
}
