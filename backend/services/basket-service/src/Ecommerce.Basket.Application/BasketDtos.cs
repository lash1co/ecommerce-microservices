using Ecommerce.Basket.Domain.Baskets;

namespace Ecommerce.Basket.Application;

public sealed record BasketItemResponse(
    Guid ProductId,
    string Title,
    decimal UnitPrice,
    string Currency,
    string? ImageUrl,
    int Quantity,
    decimal LineTotal);

public sealed record BasketResponse(
    Guid CustomerId,
    IReadOnlyCollection<BasketItemResponse> Items,
    int TotalItems,
    decimal Total,
    string? Currency,
    DateTimeOffset UpdatedOnUtc);

internal static class BasketMapper
{
    public static BasketResponse ToResponse(ShoppingBasket basket)
    {
        return new BasketResponse(
            basket.CustomerId,
            basket.Items.Select(item => new BasketItemResponse(
                item.ProductId,
                item.Title,
                item.UnitPrice,
                item.Currency,
                item.ImageUrl,
                item.Quantity,
                item.LineTotal)).ToArray(),
            basket.TotalItems,
            basket.Total,
            basket.Items.FirstOrDefault()?.Currency,
            basket.UpdatedOnUtc);
    }
}
