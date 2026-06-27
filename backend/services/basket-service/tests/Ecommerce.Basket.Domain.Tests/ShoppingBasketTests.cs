using Ecommerce.Basket.Domain.Baskets;
using Ecommerce.Basket.Domain.Common;
using Xunit;

namespace Ecommerce.Basket.Domain.Tests;

public sealed class ShoppingBasketTests
{
    [Fact]
    public void AddItem_CalculatesTotals()
    {
        var basket = CreateBasket();

        basket.AddItem(Guid.NewGuid(), "Phone", 100m, "USD", null, 2, DateTimeOffset.UtcNow);

        Assert.Equal(2, basket.TotalItems);
        Assert.Equal(200m, basket.Total);
    }

    [Fact]
    public void AddSameItem_IncreasesQuantity()
    {
        var basket = CreateBasket();
        var productId = Guid.NewGuid();
        basket.AddItem(productId, "Phone", 100m, "USD", null, 1, DateTimeOffset.UtcNow);

        basket.AddItem(productId, "Phone", 100m, "USD", null, 2, DateTimeOffset.UtcNow);

        Assert.Equal(3, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void AddItem_AboveMaximumQuantity_IsRejected()
    {
        var basket = CreateBasket();

        Assert.Throws<BasketDomainException>(() => basket.AddItem(
            Guid.NewGuid(),
            "Phone",
            100m,
            "USD",
            null,
            BasketItem.MaximumQuantity + 1,
            DateTimeOffset.UtcNow));
    }

    [Fact]
    public void AddSameItem_WithNegativeIncrement_IsRejected()
    {
        var basket = CreateBasket();
        var productId = Guid.NewGuid();
        basket.AddItem(productId, "Phone", 100m, "USD", null, 2, DateTimeOffset.UtcNow);

        Assert.Throws<BasketDomainException>(() => basket.AddItem(
            productId,
            "Phone",
            100m,
            "USD",
            null,
            -1,
            DateTimeOffset.UtcNow));
    }

    [Fact]
    public void SetItemQuantity_RefreshesPriceSnapshot()
    {
        var basket = CreateBasket();
        var productId = Guid.NewGuid();
        basket.AddItem(productId, "Phone", 100m, "USD", null, 1, DateTimeOffset.UtcNow);

        basket.SetItemQuantity(productId, "Phone", 90m, "USD", null, 2, DateTimeOffset.UtcNow);

        var item = Assert.Single(basket.Items);
        Assert.Equal(90m, item.UnitPrice);
        Assert.Equal(180m, basket.Total);
    }

    [Fact]
    public void AddItem_WithDifferentCurrency_IsRejected()
    {
        var basket = CreateBasket();
        basket.AddItem(Guid.NewGuid(), "Phone", 100m, "USD", null, 1, DateTimeOffset.UtcNow);

        Assert.Throws<BasketDomainException>(() => basket.AddItem(
            Guid.NewGuid(),
            "Book",
            20m,
            "EUR",
            null,
            1,
            DateTimeOffset.UtcNow));
    }

    [Fact]
    public void RemoveItem_RemovesItsValueFromTotals()
    {
        var basket = CreateBasket();
        var productId = Guid.NewGuid();
        basket.AddItem(productId, "Phone", 100m, "USD", null, 2, DateTimeOffset.UtcNow);

        basket.RemoveItem(productId, DateTimeOffset.UtcNow);

        Assert.Empty(basket.Items);
        Assert.Equal(0m, basket.Total);
    }

    [Fact]
    public void Restore_RehydratesPersistedItems()
    {
        var customerId = Guid.NewGuid();
        var restored = ShoppingBasket.Restore(
            customerId,
            [new BasketItem(Guid.NewGuid(), "Phone", 100m, "USD", null, 2)],
            DateTimeOffset.UtcNow);

        Assert.Equal(customerId, restored.CustomerId);
        Assert.Equal(2, restored.TotalItems);
        Assert.Equal(200m, restored.Total);
    }

    [Fact]
    public void Restore_WithMixedCurrencies_IsRejected()
    {
        Assert.Throws<BasketDomainException>(() => ShoppingBasket.Restore(
            Guid.NewGuid(),
            [
                new BasketItem(Guid.NewGuid(), "Phone", 100m, "USD", null, 1),
                new BasketItem(Guid.NewGuid(), "Book", 20m, "EUR", null, 1)
            ],
            DateTimeOffset.UtcNow));
    }

    private static ShoppingBasket CreateBasket()
    {
        return new ShoppingBasket(Guid.NewGuid(), DateTimeOffset.UtcNow);
    }
}
