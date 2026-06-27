using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using Ecommerce.Catalog.Domain.Products;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record GetProductQuery(Guid ProductId, bool IncludeUnpublished) : IRequest<ProductResponse>;

internal sealed class GetProductQueryHandler(ICatalogRepository repository)
    : IRequestHandler<GetProductQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");

        if (!request.IncludeUnpublished && product.Status != ProductStatus.Published)
        {
            throw new NotFoundException("Product was not found.");
        }

        var category = await repository.GetCategoryAsync(product.CategoryId, cancellationToken)
            ?? throw new NotFoundException("Category was not found.");
        return ProductMapper.ToResponse(product, category);
    }
}
