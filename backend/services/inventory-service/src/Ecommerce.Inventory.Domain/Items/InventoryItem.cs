using Ecommerce.Inventory.Domain.Common;

namespace Ecommerce.Inventory.Domain.Items;

public sealed class InventoryItem
{
    private InventoryItem()
    {
    }

    public InventoryItem(Guid productId, int quantityOnHand, DateTimeOffset updatedOnUtc)
    {
        if (productId == Guid.Empty)
        {
            throw new InventoryDomainException("Product is required.");
        }

        if (quantityOnHand < 0)
        {
            throw new InventoryDomainException("Stock cannot be negative.");
        }

        ProductId = productId;
        QuantityOnHand = quantityOnHand;
        UpdatedOnUtc = updatedOnUtc;
    }

    public Guid ProductId { get; private set; }
    public int QuantityOnHand { get; private set; }
    public int QuantityReserved { get; private set; }
    public int QuantityAvailable => QuantityOnHand - QuantityReserved;
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public byte[] Version { get; private set; } = [];

    public void SetStock(int quantityOnHand, DateTimeOffset updatedOnUtc)
    {
        if (quantityOnHand < QuantityReserved)
        {
            throw new InventoryDomainException(
                $"Stock cannot be lower than the {QuantityReserved} units currently reserved.");
        }

        QuantityOnHand = quantityOnHand;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void Reserve(int quantity, DateTimeOffset updatedOnUtc)
    {
        EnsurePositive(quantity);
        if (QuantityAvailable < quantity)
        {
            throw new InventoryDomainException(
                $"Insufficient stock for product {ProductId}. Available: {QuantityAvailable}, requested: {quantity}.");
        }

        QuantityReserved += quantity;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void Release(int quantity, DateTimeOffset updatedOnUtc)
    {
        EnsurePositive(quantity);
        if (QuantityReserved < quantity)
        {
            throw new InventoryDomainException("Cannot release more stock than is reserved.");
        }

        QuantityReserved -= quantity;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void Commit(int quantity, DateTimeOffset updatedOnUtc)
    {
        EnsurePositive(quantity);
        if (QuantityReserved < quantity || QuantityOnHand < quantity)
        {
            throw new InventoryDomainException("Cannot commit more stock than is reserved and on hand.");
        }

        QuantityReserved -= quantity;
        QuantityOnHand -= quantity;
        UpdatedOnUtc = updatedOnUtc;
    }

    private static void EnsurePositive(int quantity)
    {
        if (quantity <= 0)
        {
            throw new InventoryDomainException("Quantity must be greater than zero.");
        }
    }
}
