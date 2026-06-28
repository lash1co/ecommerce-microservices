using Ecommerce.Review.Domain.Common;

namespace Ecommerce.Review.Domain.Reviews;

public sealed class ReviewEligibility
{
    private ReviewEligibility() { }
    public ReviewEligibility(Guid orderId, Guid productId, Guid customerId, DateTimeOffset enabledOnUtc)
    {
        if (orderId == Guid.Empty || productId == Guid.Empty || customerId == Guid.Empty)
            throw new ReviewDomainException("Order, product and customer IDs are required.");
        OrderId = orderId; ProductId = productId; CustomerId = customerId; EnabledOnUtc = enabledOnUtc;
    }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTimeOffset EnabledOnUtc { get; private set; }
    public Guid? ReviewId { get; private set; }
    public bool IsUsed => ReviewId.HasValue;
    public void Use(Guid reviewId)
    {
        if (reviewId == Guid.Empty) throw new ReviewDomainException("Review ID is required.");
        if (IsUsed) throw new ReviewDomainException("This delivered product was already reviewed.");
        ReviewId = reviewId;
    }
}
