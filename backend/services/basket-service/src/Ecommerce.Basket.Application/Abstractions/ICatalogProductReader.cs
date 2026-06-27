namespace Ecommerce.Basket.Application.Abstractions;

public interface ICatalogProductReader
{
    Task<CatalogProductSnapshot> GetPublishedProductAsync(
        Guid productId,
        CancellationToken cancellationToken);
}

public sealed record CatalogProductSnapshot(
    Guid ProductId,
    string Title,
    decimal Price,
    string Currency,
    string? PrimaryImageUrl);
