namespace Ecommerce.Review.Application.Reviews;
public sealed record ReviewResponse(Guid Id, Guid OrderId, Guid ProductId, Guid CustomerId, int Rating, string Comment, DateTimeOffset CreatedOnUtc);
public sealed record ProductReviewsResponse(Guid ProductId, double AverageRating, int TotalCount, int Page, int PageSize, IReadOnlyCollection<ReviewResponse> Items);
