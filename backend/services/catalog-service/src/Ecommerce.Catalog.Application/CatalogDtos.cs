using Ecommerce.Catalog.Domain.Products;

namespace Ecommerce.Catalog.Application;

public sealed record CategoryResponse(Guid Id, string Name, string Slug);

public sealed record ProductImageResponse(
    Guid Id,
    string Url,
    string AltText,
    int DisplayOrder);

public sealed record ProductResponse(
    Guid Id,
    string Sku,
    string Title,
    string Description,
    decimal Price,
    string Currency,
    ProductStatus Status,
    CategoryResponse Category,
    IReadOnlyCollection<ProductImageResponse> Images,
    DateTimeOffset CreatedOnUtc,
    DateTimeOffset UpdatedOnUtc);

public sealed record ProductSummaryResponse(
    Guid Id,
    string Sku,
    string Title,
    decimal Price,
    string Currency,
    ProductStatus Status,
    Guid CategoryId,
    string CategoryName,
    string? PrimaryImageUrl);
