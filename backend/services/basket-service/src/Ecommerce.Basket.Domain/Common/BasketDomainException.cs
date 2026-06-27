namespace Ecommerce.Basket.Domain.Common;

public sealed class BasketDomainException(string message) : Exception(message);
