using Ecommerce.Catalog.Domain.Categories;
using Ecommerce.Catalog.Domain.Products;

namespace Ecommerce.Catalog.Application;

internal static class ProductMapper
{
    public static ProductResponse ToResponse(Product product, Category category)
    {
        var images = product.Images
            .OrderBy(image => image.DisplayOrder)
            .Select(image => new ProductImageResponse(
                image.Id,
                image.Url,
                image.AltText,
                image.DisplayOrder))
            .ToArray();

        return new ProductResponse(
            product.Id,
            product.Sku,
            product.Title,
            product.Description,
            product.Price,
            product.Currency,
            product.Status,
            new CategoryResponse(category.Id, category.Name, category.Slug),
            images,
            product.CreatedOnUtc,
            product.UpdatedOnUtc);
    }
}
