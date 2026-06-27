using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record UploadProductImageCommand(
    Guid ProductId,
    Stream Content,
    string FileName,
    string ContentType,
    string AltText) : IRequest<ProductImageResponse>;

public sealed record RemoveProductImageCommand(Guid ProductId, Guid ImageId) : IRequest;

internal sealed class UploadProductImageCommandHandler(
    ICatalogRepository repository,
    IProductImageStorage imageStorage)
    : IRequestHandler<UploadProductImageCommand, ProductImageResponse>
{
    public async Task<ProductImageResponse> Handle(
        UploadProductImageCommand request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");

        var imageUrl = await imageStorage.SaveAsync(
            request.Content,
            request.FileName,
            request.ContentType,
            cancellationToken);

        try
        {
            var image = product.AddImage(imageUrl, request.AltText, DateTimeOffset.UtcNow);
            await repository.AddProductImageAsync(image, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            return new ProductImageResponse(image.Id, image.Url, image.AltText, image.DisplayOrder);
        }
        catch
        {
            await imageStorage.DeleteAsync(imageUrl, cancellationToken);
            throw;
        }
    }
}

internal sealed class RemoveProductImageCommandHandler(
    ICatalogRepository repository,
    IProductImageStorage imageStorage)
    : IRequestHandler<RemoveProductImageCommand>
{
    public async Task Handle(RemoveProductImageCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");

        var imageUrl = product.RemoveImage(request.ImageId, DateTimeOffset.UtcNow);
        await repository.SaveChangesAsync(cancellationToken);
        await imageStorage.DeleteAsync(imageUrl, cancellationToken);
    }
}
