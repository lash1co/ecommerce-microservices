using Ecommerce.Basket.Domain.Baskets;

namespace Ecommerce.Basket.Application.Abstractions;

public interface IBasketRepository
{
    Task<ShoppingBasket> GetAsync(Guid customerId, CancellationToken cancellationToken);
    Task<ShoppingBasket> UpdateAsync(
        Guid customerId,
        Action<ShoppingBasket> mutation,
        CancellationToken cancellationToken);
    Task DeleteAsync(Guid customerId, CancellationToken cancellationToken);
}
