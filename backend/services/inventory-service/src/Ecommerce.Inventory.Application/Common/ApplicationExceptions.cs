namespace Ecommerce.Inventory.Application.Common;

public sealed class NotFoundException(string message) : Exception(message);
public sealed class ConflictException(string message) : Exception(message);
public sealed class ConcurrencyException(string message, Exception innerException)
    : Exception(message, innerException);
