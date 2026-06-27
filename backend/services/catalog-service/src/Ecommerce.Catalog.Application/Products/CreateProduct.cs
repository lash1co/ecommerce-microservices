using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using Ecommerce.Catalog.Domain.Products;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record CreateProductCommand(
    Guid CategoryId,
    string Sku,
    string Title,
    string Description,
    decimal Price,
    string Currency) : IRequest<ProductResponse>;

internal sealed class CreateProductCommandHandler(ICatalogRepository repository)
    : IRequestHandler<CreateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var category = await repository.GetCategoryAsync(request.CategoryId, cancellationToken)
            ?? throw new NotFoundException("Category was not found.");

        if (await repository.ProductSkuExistsAsync(request.Sku.Trim().ToUpperInvariant(), null, cancellationToken))
        {
            throw new ConflictException("A product with this SKU already exists.");
        }

        var product = new Product(
            Guid.NewGuid(),
            category.Id,
            request.Sku,
            request.Title,
            request.Description,
            request.Price,
            request.Currency,
            DateTimeOffset.UtcNow);

        await repository.AddProductAsync(product, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return ProductMapper.ToResponse(product, category);
    }
}
