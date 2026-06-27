using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record UpdateProductCommand(
    Guid ProductId,
    Guid CategoryId,
    string Title,
    string Description,
    decimal Price,
    string Currency) : IRequest<ProductResponse>;

internal sealed class UpdateProductCommandHandler(ICatalogRepository repository)
    : IRequestHandler<UpdateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");
        var category = await repository.GetCategoryAsync(request.CategoryId, cancellationToken)
            ?? throw new NotFoundException("Category was not found.");

        product.UpdateDetails(
            category.Id,
            request.Title,
            request.Description,
            request.Price,
            request.Currency,
            DateTimeOffset.UtcNow);

        await repository.SaveChangesAsync(cancellationToken);
        return ProductMapper.ToResponse(product, category);
    }
}
