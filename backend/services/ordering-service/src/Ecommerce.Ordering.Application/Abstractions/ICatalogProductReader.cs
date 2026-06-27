namespace Ecommerce.Ordering.Application.Abstractions;

public interface ICatalogProductReader
{
    Task<CatalogOrderProduct> GetPublishedProductAsync(Guid productId, CancellationToken cancellationToken);
}

public sealed record CatalogOrderProduct(Guid Id, string Title, decimal Price, string Currency);
