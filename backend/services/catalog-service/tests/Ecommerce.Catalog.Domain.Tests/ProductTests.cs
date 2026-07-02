using Ecommerce.Catalog.Domain.Common;
using Ecommerce.Catalog.Domain.Products;
using Xunit;

namespace Ecommerce.Catalog.Domain.Tests;

public sealed class ProductTests
{
    [Fact]
    public void Create_StartsAsDraftAndNormalizesCommercialData()
    {
        var product = CreateProduct(price: 19.999m);

        Assert.Equal(ProductStatus.Draft, product.Status);
        Assert.Equal("SKU-001", product.Sku);
        Assert.Equal("USD", product.Currency);
        Assert.Equal(20.00m, product.Price);
    }

    [Fact]
    public void Publish_WithoutImage_IsRejected()
    {
        var product = CreateProduct();

        var exception = Assert.Throws<DomainException>(() => product.Publish(DateTimeOffset.UtcNow));

        Assert.Contains("image", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Publish_WithImage_ChangesStatus()
    {
        var product = CreateProduct();
        product.AddImage("/catalog-images/product.webp", "Product", DateTimeOffset.UtcNow);

        product.Publish(DateTimeOffset.UtcNow);

        Assert.Equal(ProductStatus.Published, product.Status);
    }

    [Fact]
    public void AddImage_BeyondMaximum_IsRejected()
    {
        var product = CreateProduct();
        for (var index = 0; index < Product.MaximumImages; index++)
        {
            product.AddImage($"/catalog-images/{index}.webp", $"Image {index}", DateTimeOffset.UtcNow);
        }

        Assert.Throws<DomainException>(() =>
            product.AddImage("/catalog-images/extra.webp", "Extra", DateTimeOffset.UtcNow));
    }

    [Fact]
    public void RemoveLastImage_FromPublishedProduct_IsRejected()
    {
        var product = CreateProduct();
        var image = product.AddImage("/catalog-images/product.webp", "Product", DateTimeOffset.UtcNow);
        product.Publish(DateTimeOffset.UtcNow);

        Assert.Throws<DomainException>(() => product.RemoveImage(image.Id, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void UpdateDetails_AfterArchive_IsRejected()
    {
        var product = CreateProduct();
        product.Archive(DateTimeOffset.UtcNow);

        Assert.Throws<DomainException>(() => product.UpdateDetails(
            Guid.NewGuid(),
            "Updated",
            "Updated description",
            25m,
            "USD",
            DateTimeOffset.UtcNow));
    }

    [Fact]
    public void RestoreToDraft_AfterArchive_AllowsEditingAndPublishingAgain()
    {
        var product = CreateProduct();
        product.AddImage("/catalog-images/product.webp", "Product", DateTimeOffset.UtcNow);
        product.Publish(DateTimeOffset.UtcNow);
        product.Archive(DateTimeOffset.UtcNow);

        product.RestoreToDraft(DateTimeOffset.UtcNow);
        product.UpdateDetails(Guid.NewGuid(), "Restored", "Restored description", 30m, "COP", DateTimeOffset.UtcNow);
        product.Publish(DateTimeOffset.UtcNow);

        Assert.Equal(ProductStatus.Published, product.Status);
        Assert.Equal("Restored", product.Title);
    }

    [Fact]
    public void PermanentDeletion_RequiresArchivedStatus()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(product.EnsureCanBePermanentlyDeleted);

        product.Archive(DateTimeOffset.UtcNow);
        product.EnsureCanBePermanentlyDeleted();
    }

    [Fact]
    public void RestoreToDraft_WhenNotArchived_IsRejected()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() => product.RestoreToDraft(DateTimeOffset.UtcNow));
    }

    private static Product CreateProduct(decimal price = 19.99m)
    {
        return new Product(
            Guid.NewGuid(),
            Guid.NewGuid(),
            " sku-001 ",
            "Test product",
            "Test description",
            price,
            "usd",
            DateTimeOffset.UtcNow);
    }
}
