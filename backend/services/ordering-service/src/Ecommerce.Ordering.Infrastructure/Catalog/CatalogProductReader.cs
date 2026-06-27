using System.Net;
using System.Net.Http.Json;
using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Application.Common;

namespace Ecommerce.Ordering.Infrastructure.Catalog;

internal sealed class CatalogProductReader(HttpClient client) : ICatalogProductReader
{
    public async Task<CatalogOrderProduct> GetPublishedProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.GetAsync($"/api/catalog/products/{productId}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound) throw new ProductUnavailableException($"Product {productId} is not available.");
            response.EnsureSuccessStatusCode();
            var product = await response.Content.ReadFromJsonAsync<ProductResponse>(cancellationToken)
                ?? throw new CatalogUnavailableException("Catalog returned an empty response.", new InvalidOperationException());
            return new CatalogOrderProduct(product.Id, product.Title, product.Price, product.Currency);
        }
        catch (ProductUnavailableException) { throw; }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        { throw new CatalogUnavailableException("Catalog is temporarily unavailable.", exception); }
    }
    private sealed record ProductResponse(Guid Id, string Title, decimal Price, string Currency);
}
