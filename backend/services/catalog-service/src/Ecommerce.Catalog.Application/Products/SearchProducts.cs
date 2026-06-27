using Ecommerce.Catalog.Application.Abstractions;
using Ecommerce.Catalog.Application.Common;
using MediatR;

namespace Ecommerce.Catalog.Application.Products;

public sealed record SearchProductsQuery(
    string? Search,
    Guid? CategoryId,
    decimal? MinimumPrice,
    decimal? MaximumPrice,
    string SortBy,
    int Page,
    int PageSize,
    bool IncludeUnpublished) : IRequest<PagedResult<ProductSummaryResponse>>;

internal sealed class SearchProductsQueryHandler(ICatalogRepository repository)
    : IRequestHandler<SearchProductsQuery, PagedResult<ProductSummaryResponse>>
{
    public Task<PagedResult<ProductSummaryResponse>> Handle(
        SearchProductsQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        var criteria = new ProductSearchCriteria(
            request.Search?.Trim(),
            request.CategoryId,
            request.MinimumPrice,
            request.MaximumPrice,
            request.SortBy.Trim().ToLowerInvariant(),
            page,
            pageSize,
            request.IncludeUnpublished);

        return repository.SearchProductsAsync(criteria, cancellationToken);
    }
}
