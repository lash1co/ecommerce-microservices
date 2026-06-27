namespace Ecommerce.Ordering.Application.Common;

public sealed class OrderNotFoundException(string message) : Exception(message);
public sealed class ProductUnavailableException(string message) : Exception(message);
public sealed class CatalogUnavailableException(string message, Exception innerException) : Exception(message, innerException);
