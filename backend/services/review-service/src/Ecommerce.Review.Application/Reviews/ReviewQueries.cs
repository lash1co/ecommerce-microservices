using Ecommerce.Review.Application.Abstractions;
using MediatR;

namespace Ecommerce.Review.Application.Reviews;

public sealed record GetProductReviewsQuery(Guid ProductId, int Page, int PageSize) : IRequest<ProductReviewsResponse>;
public sealed record GetCustomerReviewsQuery(Guid CustomerId) : IRequest<IReadOnlyCollection<ReviewResponse>>;

internal sealed class GetProductReviewsQueryHandler(IReviewRepository repository) : IRequestHandler<GetProductReviewsQuery, ProductReviewsResponse>
{
    public async Task<ProductReviewsResponse> Handle(GetProductReviewsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page); var pageSize = Math.Clamp(request.PageSize, 1, 50);
        var result = await repository.ListProductReviewsAsync(request.ProductId, page, pageSize, cancellationToken);
        return new(request.ProductId, result.Average, result.TotalCount, page, pageSize, result.Items.Select(CreateReviewCommandHandler.Map).ToArray());
    }
}
internal sealed class GetCustomerReviewsQueryHandler(IReviewRepository repository) : IRequestHandler<GetCustomerReviewsQuery, IReadOnlyCollection<ReviewResponse>>
{
    public async Task<IReadOnlyCollection<ReviewResponse>> Handle(GetCustomerReviewsQuery request, CancellationToken cancellationToken) =>
        (await repository.ListCustomerReviewsAsync(request.CustomerId, cancellationToken)).Select(CreateReviewCommandHandler.Map).ToArray();
}
