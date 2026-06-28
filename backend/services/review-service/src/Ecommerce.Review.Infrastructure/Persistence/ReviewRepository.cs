using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Review.Application.Abstractions;
using Ecommerce.Review.Domain.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Review.Infrastructure.Persistence;

internal sealed class ReviewRepository(ReviewDbContext db) : IReviewRepository
{
    public Task<ReviewEligibility?> GetEligibilityAsync(Guid orderId, Guid productId, CancellationToken token) => db.ReviewEligibilities.SingleOrDefaultAsync(value => value.OrderId == orderId && value.ProductId == productId, token);
    public Task<bool> InboxContainsAsync(Guid messageId, CancellationToken token) => db.InboxMessages.AnyAsync(value => value.Id == messageId, token);
    public Task AddEligibilityAsync(ReviewEligibility value, CancellationToken token) => db.ReviewEligibilities.AddAsync(value, token).AsTask();
    public Task AddReviewAsync(ProductReview value, CancellationToken token) => db.Reviews.AddAsync(value, token).AsTask();
    public async Task<(IReadOnlyCollection<ProductReview> Items, int TotalCount, double Average)> ListProductReviewsAsync(Guid productId, int page, int pageSize, CancellationToken token)
    {
        var query = db.Reviews.AsNoTracking().Where(value => value.ProductId == productId);
        var count = await query.CountAsync(token); var average = count == 0 ? 0 : await query.AverageAsync(value => value.Rating, token);
        var items = await query.OrderByDescending(value => value.CreatedOnUtc).Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync(token);
        return (items, count, Math.Round(average, 2));
    }
    public async Task<IReadOnlyCollection<ProductReview>> ListCustomerReviewsAsync(Guid customerId, CancellationToken token) =>
        await db.Reviews.AsNoTracking().Where(value => value.CustomerId == customerId).OrderByDescending(value => value.CreatedOnUtc).ToArrayAsync(token);
    public void AddInbox(InboxMessage value) => db.InboxMessages.Add(value);
    public void AddOutbox(OutboxMessage value) => db.OutboxMessages.Add(value);
    public Task SaveChangesAsync(CancellationToken token) => db.SaveChangesAsync(token);
}
