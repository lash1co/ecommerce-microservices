namespace Ecommerce.Ordering.Domain.Common;

public sealed class OrderingDomainException(string message) : Exception(message);
