namespace Ecommerce.Inventory.Domain.Common;

public sealed class InventoryDomainException(string message) : Exception(message);
