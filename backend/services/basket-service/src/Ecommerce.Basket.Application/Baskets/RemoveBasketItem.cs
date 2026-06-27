using Ecommerce.Basket.Application.Abstractions;
using MediatR;

namespace Ecommerce.Basket.Application.Baskets;

public sealed record RemoveBasketItemCommand(Guid CustomerId, Guid ProductId) : IRequest<BasketResponse>;

internal sealed class RemoveBasketItemCommandHandler(IBasketRepository repository)
    : IRequestHandler<RemoveBasketItemCommand, BasketResponse>
{
    public async Task<BasketResponse> Handle(
        RemoveBasketItemCommand request,
        CancellationToken cancellationToken)
    {
        var basket = await repository.UpdateAsync(
            request.CustomerId,
            current => current.RemoveItem(request.ProductId, DateTimeOffset.UtcNow),
            cancellationToken);
        return BasketMapper.ToResponse(basket);
    }
}
