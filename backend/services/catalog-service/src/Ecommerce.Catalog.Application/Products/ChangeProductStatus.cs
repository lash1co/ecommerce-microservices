using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record PublishProductCommand(Guid ProductId) : IRequest<ProductResponse>;
public sealed record ArchiveProductCommand(Guid ProductId) : IRequest<ProductResponse>;
public sealed record RestoreProductCommand(Guid ProductId) : IRequest<ProductResponse>;

internal sealed class PublishProductCommandHandler(ICatalogRepository repository)
    : IRequestHandler<PublishProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(PublishProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");
        var category = await repository.GetCategoryAsync(product.CategoryId, cancellationToken)
            ?? throw new NotFoundException("Category was not found.");

        product.Publish(DateTimeOffset.UtcNow);
        await repository.SaveChangesAsync(cancellationToken);
        return ProductMapper.ToResponse(product, category);
    }
}

internal sealed class ArchiveProductCommandHandler(ICatalogRepository repository)
    : IRequestHandler<ArchiveProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(ArchiveProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");
        var category = await repository.GetCategoryAsync(product.CategoryId, cancellationToken)
            ?? throw new NotFoundException("Category was not found.");

        product.Archive(DateTimeOffset.UtcNow);
        await repository.SaveChangesAsync(cancellationToken);
        return ProductMapper.ToResponse(product, category);
    }
}

internal sealed class RestoreProductCommandHandler(ICatalogRepository repository)
    : IRequestHandler<RestoreProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(RestoreProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product was not found.");
        var category = await repository.GetCategoryAsync(product.CategoryId, cancellationToken)
            ?? throw new NotFoundException("Category was not found.");

        product.RestoreToDraft(DateTimeOffset.UtcNow);
        await repository.SaveChangesAsync(cancellationToken);
        return ProductMapper.ToResponse(product, category);
    }
}
