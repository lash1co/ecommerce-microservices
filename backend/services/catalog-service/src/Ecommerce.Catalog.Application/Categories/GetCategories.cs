using Ecommerce.Catalog.Application.Abstractions;
using MediatR;

namespace Ecommerce.Catalog.Application.Categories;

public sealed record GetCategoriesQuery : IRequest<IReadOnlyCollection<CategoryResponse>>;

internal sealed class GetCategoriesQueryHandler(ICatalogRepository repository)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyCollection<CategoryResponse>>
{
    public async Task<IReadOnlyCollection<CategoryResponse>> Handle(
        GetCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await repository.GetCategoriesAsync(cancellationToken);
        return categories
            .Select(category => new CategoryResponse(category.Id, category.Name, category.Slug))
            .ToArray();
    }
}
