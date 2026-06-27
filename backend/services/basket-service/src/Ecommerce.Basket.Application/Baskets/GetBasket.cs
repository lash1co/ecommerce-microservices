using Ecommerce.Basket.Application.Abstractions;
using MediatR;

namespace Ecommerce.Basket.Application.Baskets;

public sealed record GetBasketQuery(Guid CustomerId) : IRequest<BasketResponse>;

internal sealed class GetBasketQueryHandler(IBasketRepository repository)
    : IRequestHandler<GetBasketQuery, BasketResponse>
{
    public async Task<BasketResponse> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        var basket = await repository.GetAsync(request.CustomerId, cancellationToken);
        return BasketMapper.ToResponse(basket);
    }
}
