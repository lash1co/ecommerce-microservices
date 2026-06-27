namespace Ecommerce.Catalog.Infrastructure.Images;

public sealed class ImageStorageOptions
{
    public const string SectionName = "ImageStorage";

    public string RootPath { get; init; } = "storage/catalog-images";
    public string PublicBasePath { get; init; } = "/catalog-images";
    public long MaximumFileSizeBytes { get; init; } = 5 * 1024 * 1024;
}
