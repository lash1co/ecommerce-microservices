using Ecommerce.Catalog.Application;
using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using Ecommerce.Catalog.Domain.Categories;
using Ecommerce.Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Catalog.Infrastructure.Persistence;

internal sealed class CatalogRepository(CatalogDbContext dbContext) : ICatalogRepository
{
    public Task AddCategoryAsync(Category category, CancellationToken cancellationToken)
    {
        return dbContext.Categories.AddAsync(category, cancellationToken).AsTask();
    }

    public Task<Category?> GetCategoryAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Category>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToArrayAsync(cancellationToken);
    }

    public Task<bool> CategorySlugExistsAsync(string slug, CancellationToken cancellationToken)
    {
        return dbContext.Categories.AnyAsync(category => category.Slug == slug, cancellationToken);
    }

    public Task AddProductAsync(Product product, CancellationToken cancellationToken)
    {
        return dbContext.Products.AddAsync(product, cancellationToken).AsTask();
    }

    public Task AddProductImageAsync(ProductImage image, CancellationToken cancellationToken)
    {
        return dbContext.ProductImages.AddAsync(image, cancellationToken).AsTask();
    }

    public void RemoveProduct(Product product)
    {
        dbContext.Products.Remove(product);
    }

    public Task<Product?> GetProductAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Products
            .Include(product => product.Images)
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public Task<bool> ProductSkuExistsAsync(
        string sku,
        Guid? excludingProductId,
        CancellationToken cancellationToken)
    {
        return dbContext.Products.AnyAsync(
            product => product.Sku == sku &&
                       (!excludingProductId.HasValue || product.Id != excludingProductId.Value),
            cancellationToken);
    }

    public async Task<PagedResult<ProductSummaryResponse>> SearchProductsAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var products = dbContext.Products.AsNoTracking();

        if (!criteria.IncludeUnpublished)
        {
            products = products.Where(product => product.Status == ProductStatus.Published);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var pattern = $"%{criteria.Search}%";
            products = products.Where(product =>
                EF.Functions.ILike(product.Title, pattern) ||
                EF.Functions.ILike(product.Description, pattern) ||
                EF.Functions.ILike(product.Sku, pattern));
        }

        if (criteria.CategoryId.HasValue)
        {
            products = products.Where(product => product.CategoryId == criteria.CategoryId.Value);
        }

        if (criteria.MinimumPrice.HasValue)
        {
            products = products.Where(product => product.Price >= criteria.MinimumPrice.Value);
        }

        if (criteria.MaximumPrice.HasValue)
        {
            products = products.Where(product => product.Price <= criteria.MaximumPrice.Value);
        }

        var totalCount = await products.CountAsync(cancellationToken);
        products = criteria.SortBy switch
        {
            "price-asc" => products.OrderBy(product => product.Price).ThenBy(product => product.Title),
            "price-desc" => products.OrderByDescending(product => product.Price).ThenBy(product => product.Title),
            "title" => products.OrderBy(product => product.Title),
            _ => products.OrderByDescending(product => product.CreatedOnUtc)
        };

        var query =
            from product in products
            join category in dbContext.Categories.AsNoTracking()
                on product.CategoryId equals category.Id
            select new ProductSummaryResponse(
                product.Id,
                product.Sku,
                product.Title,
                product.Price,
                product.Currency,
                product.Status,
                category.Id,
                category.Name,
                product.Images
                    .OrderBy(image => image.DisplayOrder)
                    .Select(image => image.Url)
                    .FirstOrDefault());

        var items = await query
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<ProductSummaryResponse>(
            items,
            criteria.Page,
            criteria.PageSize,
            totalCount);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
