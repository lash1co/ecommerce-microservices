using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record DeleteProductCommand(Guid ProductId) : IRequest;

internal sealed class DeleteProductCommandHandler(
    ICatalogRepository repository,
    IProductImageStorage imageStorage)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");

        product.EnsureCanBePermanentlyDeleted();

        foreach (var image in product.Images)
        {
            await imageStorage.DeleteAsync(image.Url, cancellationToken);
        }

        repository.RemoveProduct(product);
        await repository.SaveChangesAsync(cancellationToken);
    }
}
