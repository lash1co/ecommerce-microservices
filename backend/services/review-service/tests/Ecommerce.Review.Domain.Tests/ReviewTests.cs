using Ecommerce.Review.Domain.Common;
using Ecommerce.Review.Domain.Reviews;
using Xunit;

namespace Ecommerce.Review.Domain.Tests;
public sealed class ReviewTests
{
    [Fact] public void Rating_must_be_between_one_and_five() => Assert.Throws<ReviewDomainException>(() => CreateReview(6, "Good"));
    [Fact] public void Comment_is_required() => Assert.Throws<ReviewDomainException>(() => CreateReview(5, " "));
    [Fact] public void Valid_review_normalizes_comment() => Assert.Equal("Excellent", CreateReview(5, "  Excellent  ").Comment);
    [Fact] public void Eligibility_can_only_be_used_once() { var value = new ReviewEligibility(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow); value.Use(Guid.NewGuid()); Assert.Throws<ReviewDomainException>(() => value.Use(Guid.NewGuid())); }
    private static ProductReview CreateReview(int rating, string comment) => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), rating, comment, DateTimeOffset.UtcNow);
}
