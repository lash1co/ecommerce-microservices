namespace Ecommerce.Basket.Application.Common;

public sealed class ProductUnavailableException(string message) : Exception(message);
public sealed class BasketBusyException(string message) : Exception(message);
public sealed class CatalogUnavailableException(string message, Exception innerException)
    : Exception(message, innerException);
