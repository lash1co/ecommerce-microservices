namespace Ecommerce.Basket.Infrastructure.Catalog;

public sealed class CatalogOptions
{
    public const string SectionName = "Catalog";

    public string BaseUrl { get; init; } = "http://localhost:5265";
}
