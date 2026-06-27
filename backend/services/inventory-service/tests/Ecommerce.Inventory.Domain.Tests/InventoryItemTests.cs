using Ecommerce.Inventory.Domain.Common;
using Ecommerce.Inventory.Domain.Items;
using Xunit;

namespace Ecommerce.Inventory.Domain.Tests;

public sealed class InventoryItemTests
{
    [Fact]
    public void Reserve_ReducesAvailableQuantity()
    {
        var item = CreateItem(10);

        item.Reserve(3, DateTimeOffset.UtcNow);

        Assert.Equal(10, item.QuantityOnHand);
        Assert.Equal(3, item.QuantityReserved);
        Assert.Equal(7, item.QuantityAvailable);
    }

    [Fact]
    public void Reserve_WhenStockIsInsufficient_IsRejected()
    {
        var item = CreateItem(2);

        Assert.Throws<InventoryDomainException>(() => item.Reserve(3, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Release_RestoresAvailableQuantity()
    {
        var item = CreateItem(10);
        item.Reserve(4, DateTimeOffset.UtcNow);

        item.Release(4, DateTimeOffset.UtcNow);

        Assert.Equal(0, item.QuantityReserved);
        Assert.Equal(10, item.QuantityAvailable);
    }

    [Fact]
    public void Commit_DeductsReservedStockFromOnHand()
    {
        var item = CreateItem(10);
        item.Reserve(4, DateTimeOffset.UtcNow);

        item.Commit(4, DateTimeOffset.UtcNow);

        Assert.Equal(6, item.QuantityOnHand);
        Assert.Equal(0, item.QuantityReserved);
        Assert.Equal(6, item.QuantityAvailable);
    }

    [Fact]
    public void SetStock_BelowReservedQuantity_IsRejected()
    {
        var item = CreateItem(10);
        item.Reserve(5, DateTimeOffset.UtcNow);

        Assert.Throws<InventoryDomainException>(() => item.SetStock(4, DateTimeOffset.UtcNow));
    }

    private static InventoryItem CreateItem(int quantity)
    {
        return new InventoryItem(Guid.NewGuid(), quantity, DateTimeOffset.UtcNow);
    }
}
