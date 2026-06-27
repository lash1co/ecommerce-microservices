using Ecommerce.Basket.Application.Abstractions;
using MediatR;

namespace Ecommerce.Basket.Application.Baskets;

public sealed record AddBasketItemCommand(
    Guid CustomerId,
    Guid ProductId,
    int Quantity) : IRequest<BasketResponse>;

internal sealed class AddBasketItemCommandHandler(
    IBasketRepository repository,
    ICatalogProductReader catalogProductReader)
    : IRequestHandler<AddBasketItemCommand, BasketResponse>
{
    public async Task<BasketResponse> Handle(
        AddBasketItemCommand request,
        CancellationToken cancellationToken)
    {
        var product = await catalogProductReader.GetPublishedProductAsync(
            request.ProductId,
            cancellationToken);
        var basket = await repository.UpdateAsync(
            request.CustomerId,
            current => current.AddItem(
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
