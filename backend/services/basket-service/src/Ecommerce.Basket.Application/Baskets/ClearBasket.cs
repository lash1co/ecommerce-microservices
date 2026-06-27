using Ecommerce.Basket.Application.Abstractions;
using MediatR;

namespace Ecommerce.Basket.Application.Baskets;

public sealed record ClearBasketCommand(Guid CustomerId) : IRequest;

internal sealed class ClearBasketCommandHandler(IBasketRepository repository)
    : IRequestHandler<ClearBasketCommand>
{
    public Task Handle(ClearBasketCommand request, CancellationToken cancellationToken)
    {
        return repository.DeleteAsync(request.CustomerId, cancellationToken);
    }
}
