using Ecommerce.Basket.Application.Abstractions;
using MediatR;

namespace Ecommerce.Basket.Application.Baskets;

public sealed record UpdateBasketItemCommand(
    Guid CustomerId,
    Guid ProductId,
    int Quantity) : IRequest<BasketResponse>;

internal sealed class UpdateBasketItemCommandHandler(
    IBasketRepository repository,
    ICatalogProductReader catalogProductReader)
    : IRequestHandler<UpdateBasketItemCommand, BasketResponse>
{
    public async Task<BasketResponse> Handle(
        UpdateBasketItemCommand request,
        CancellationToken cancellationToken)
    {
        var product = await catalogProductReader.GetPublishedProductAsync(
            request.ProductId,
            cancellationToken);
        var basket = await repository.UpdateAsync(
            request.CustomerId,
            current => current.SetItemQuantity(
                product.ProductId,
                product.Title,
                product.Price,
                product.Currency,
                product.PrimaryImageUrl,
                request.Quantity,
                DateTimeOffset.UtcNow),
            cancellationToken);
        return BasketMapper.ToResponse(basket);
    }
}
