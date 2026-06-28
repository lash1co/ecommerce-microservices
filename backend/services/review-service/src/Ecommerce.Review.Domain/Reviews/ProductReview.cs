using Ecommerce.Review.Domain.Common;

namespace Ecommerce.Review.Domain.Reviews;

public sealed class ProductReview
{
    private ProductReview() { }
    public ProductReview(Guid id, Guid orderId, Guid productId, Guid customerId, int rating, string comment, DateTimeOffset createdOnUtc)
    {
        if (id == Guid.Empty || orderId == Guid.Empty || productId == Guid.Empty || customerId == Guid.Empty)
            throw new ReviewDomainException("Review identifiers are required.");
        if (rating is < 1 or > 5) throw new ReviewDomainException("Rating must be between 1 and 5.");
        if (string.IsNullOrWhiteSpace(comment)) throw new ReviewDomainException("Comment is required.");
        var normalized = comment.Trim();
        if (normalized.Length > 1000) throw new ReviewDomainException("Comment cannot exceed 1000 characters.");
        Id = id; OrderId = orderId; ProductId = productId; CustomerId = customerId;
        Rating = rating; Comment = normalized; CreatedOnUtc = createdOnUtc;
    }
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid CustomerId { get; private set; }
    public int Rating { get; private set; }
    public string Comment { get; private set; } = string.Empty;
    public DateTimeOffset CreatedOnUtc { get; private set; }
}
