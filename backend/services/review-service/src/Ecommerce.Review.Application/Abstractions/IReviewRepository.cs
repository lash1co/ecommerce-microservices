using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Review.Domain.Reviews;

namespace Ecommerce.Review.Application.Abstractions;

public interface IReviewRepository
{
    Task<ReviewEligibility?> GetEligibilityAsync(Guid orderId, Guid productId, CancellationToken cancellationToken);
    Task<bool> InboxContainsAsync(Guid messageId, CancellationToken cancellationToken);
    Task AddEligibilityAsync(ReviewEligibility eligibility, CancellationToken cancellationToken);
    Task AddReviewAsync(ProductReview review, CancellationToken cancellationToken);
    Task<(IReadOnlyCollection<ProductReview> Items, int TotalCount, double Average)> ListProductReviewsAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ProductReview>> ListCustomerReviewsAsync(Guid customerId, CancellationToken cancellationToken);
    void AddInbox(InboxMessage message);
    void AddOutbox(OutboxMessage message);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
