using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.Review.Application.Abstractions;
using Ecommerce.Review.Domain.Reviews;
using MediatR;

namespace Ecommerce.Review.Application.Reviews;

public sealed record RegisterReviewEligibilityCommand(Guid MessageId, string EventType, Guid OrderId, Guid CustomerId, IReadOnlyCollection<Guid> ProductIds) : IRequest;

internal sealed class RegisterReviewEligibilityCommandHandler(IReviewRepository repository) : IRequestHandler<RegisterReviewEligibilityCommand>
{
    public async Task Handle(RegisterReviewEligibilityCommand request, CancellationToken cancellationToken)
    {
        if (await repository.InboxContainsAsync(request.MessageId, cancellationToken)) return;
        var now = DateTimeOffset.UtcNow;
        foreach (var productId in request.ProductIds.Distinct())
        {
            if (await repository.GetEligibilityAsync(request.OrderId, productId, cancellationToken) is null)
                await repository.AddEligibilityAsync(new ReviewEligibility(request.OrderId, productId, request.CustomerId, now), cancellationToken);
        }
        repository.AddInbox(new InboxMessage(request.MessageId, request.EventType, now));
        await repository.SaveChangesAsync(cancellationToken);
    }
}
