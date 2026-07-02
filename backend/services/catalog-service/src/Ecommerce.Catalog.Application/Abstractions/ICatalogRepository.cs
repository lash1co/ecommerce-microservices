using Ecommerce.Catalog.Application.Common;
using Ecommerce.Catalog.Domain.Categories;
using Ecommerce.Catalog.Domain.Products;

namespace Ecommerce.Catalog.Application.Abstractions;

public interface ICatalogRepository
{
    Task AddCategoryAsync(Category category, CancellationToken cancellationToken);
    Task<Category?> GetCategoryAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Category>> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<bool> CategorySlugExistsAsync(string slug, CancellationToken cancellationToken);
    Task AddProductAsync(Product product, CancellationToken cancellationToken);
    Task AddProductImageAsync(ProductImage image, CancellationToken cancellationToken);
    void RemoveProduct(Product product);
    Task<Product?> GetProductAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ProductSkuExistsAsync(string sku, Guid? excludingProductId, CancellationToken cancellationToken);
    Task<PagedResult<ProductSummaryResponse>> SearchProductsAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public sealed record ProductSearchCriteria(
    string? Search,
    Guid? CategoryId,
    decimal? MinimumPrice,
    decimal? MaximumPrice,
    string SortBy,
    int Page,
    int PageSize,
    bool IncludeUnpublished);
