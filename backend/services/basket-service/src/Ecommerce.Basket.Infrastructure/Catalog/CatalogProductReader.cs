using System.Net;
using System.Net.Http.Json;
using Ecommerce.Basket.Application.Abstractions;
using Ecommerce.Basket.Application.Common;

namespace Ecommerce.Basket.Infrastructure.Catalog;

internal sealed class CatalogProductReader(HttpClient httpClient) : ICatalogProductReader
{
    public async Task<CatalogProductSnapshot> GetPublishedProductAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync(
                $"/api/catalog/products/{productId}",
                cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ProductUnavailableException("The product is not available for purchase.");
            }

            response.EnsureSuccessStatusCode();
            var product = await response.Content.ReadFromJsonAsync<CatalogProductResponse>(cancellationToken)
                ?? throw new CatalogUnavailableException(
                    "Catalog returned an empty product response.",
                    new InvalidOperationException("Empty catalog response."));

            return new CatalogProductSnapshot(
                product.Id,
                product.Title,
                product.Price,
                product.Currency,
                product.Images.OrderBy(image => image.DisplayOrder).FirstOrDefault()?.Url);
        }
        catch (ProductUnavailableException)
        {
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            throw new CatalogUnavailableException(
                "Catalog is temporarily unavailable. Retry the request.",
                exception);
        }
    }

    private sealed record CatalogProductResponse(
        Guid Id,
        string Title,
        decimal Price,
        string Currency,
        IReadOnlyCollection<CatalogImageResponse> Images);
    private sealed record CatalogImageResponse(string Url, int DisplayOrder);
}
