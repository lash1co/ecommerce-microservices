namespace Ecommerce.Catalog.Application.Abstractions;

public interface IProductImageStorage
{
    Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);

    Task DeleteAsync(string imageUrl, CancellationToken cancellationToken);
}
