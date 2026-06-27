using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using Ecommerce.Catalog.Domain.Categories;
using MediatR;

namespace Ecommerce.Catalog.Application.Categories;

public sealed record CreateCategoryCommand(string Name) : IRequest<CategoryResponse>;

internal sealed class CreateCategoryCommandHandler(ICatalogRepository repository)
    : IRequestHandler<CreateCategoryCommand, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var slug = SlugGenerator.Create(request.Name);
        if (await repository.CategorySlugExistsAsync(slug, cancellationToken))
        {
            throw new ConflictException("A category with this name already exists.");
        }

        var category = new Category(Guid.NewGuid(), request.Name, slug, DateTimeOffset.UtcNow);
        await repository.AddCategoryAsync(category, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return new CategoryResponse(category.Id, category.Name, category.Slug);
    }
}
