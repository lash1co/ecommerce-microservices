using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Review.Application.Abstractions;
using Ecommerce.Review.Application.Common;
using Ecommerce.Review.Contracts.IntegrationEvents;
using Ecommerce.Review.Domain.Reviews;
using MediatR;

namespace Ecommerce.Review.Application.Reviews;

public sealed record CreateReviewCommand(Guid CustomerId, Guid OrderId, Guid ProductId, int Rating, string Comment) : IRequest<ReviewResponse>;

internal sealed class CreateReviewCommandHandler(IReviewRepository repository) : IRequestHandler<CreateReviewCommand, ReviewResponse>
{
    public async Task<ReviewResponse> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var eligibility = await repository.GetEligibilityAsync(request.OrderId, request.ProductId, cancellationToken);
        if (eligibility is null || eligibility.CustomerId != request.CustomerId)
            throw new ReviewNotAllowedException("The product can only be reviewed after its order is delivered.");
        if (eligibility.IsUsed) throw new ReviewNotAllowedException("This delivered product was already reviewed.");

        var now = DateTimeOffset.UtcNow;
        var review = new ProductReview(Guid.NewGuid(), request.OrderId, request.ProductId, request.CustomerId, request.Rating, request.Comment, now);
        eligibility.Use(review.Id);
        await repository.AddReviewAsync(review, cancellationToken);
        var integrationEvent = new ReviewCreatedIntegrationEvent(Guid.NewGuid(), now, review.Id, review.OrderId, review.ProductId, review.CustomerId, review.Rating);
        repository.AddOutbox(OutboxMessage.FromEvent(integrationEvent, JsonSerializer.Serialize(integrationEvent, new JsonSerializerOptions(JsonSerializerDefaults.Web))));
        await repository.SaveChangesAsync(cancellationToken);
        return Map(review);
    }
    internal static ReviewResponse Map(ProductReview value) => new(value.Id, value.OrderId, value.ProductId, value.CustomerId, value.Rating, value.Comment, value.CreatedOnUtc);
}
