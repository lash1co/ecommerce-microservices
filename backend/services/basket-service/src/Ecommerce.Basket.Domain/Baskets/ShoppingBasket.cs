using Ecommerce.Basket.Domain.Common;

namespace Ecommerce.Basket.Domain.Baskets;

public sealed class ShoppingBasket
{
    private readonly List<BasketItem> _items = [];

    public ShoppingBasket(Guid customerId, DateTimeOffset updatedOnUtc)
    {
        if (customerId == Guid.Empty)
        {
            throw new BasketDomainException("Customer is required.");
        }

        CustomerId = customerId;
        UpdatedOnUtc = updatedOnUtc;
    }

    public Guid CustomerId { get; }
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public IReadOnlyCollection<BasketItem> Items => _items.AsReadOnly();
    public int TotalItems => _items.Sum(item => item.Quantity);
    public decimal Total => _items.Sum(item => item.LineTotal);

    public void AddItem(
        Guid productId,
        string title,
        decimal unitPrice,
        string currency,
        string? imageUrl,
        int quantity,
        DateTimeOffset updatedOnUtc)
    {
        EnsureSingleCurrency(currency);
        var existing = _items.FirstOrDefault(item => item.ProductId == productId);
        if (existing is null)
        {
            _items.Add(new BasketItem(productId, title, unitPrice, currency, imageUrl, quantity));
        }
        else
        {
            existing.Increase(quantity, title, unitPrice, currency, imageUrl);
        }

        UpdatedOnUtc = updatedOnUtc;
    }

    public void SetItemQuantity(
        Guid productId,
        string title,
        decimal unitPrice,
        string currency,
        string? imageUrl,
        int quantity,
        DateTimeOffset updatedOnUtc)
    {
        EnsureSingleCurrency(currency);
        var existing = _items.FirstOrDefault(item => item.ProductId == productId)
            ?? throw new BasketDomainException("Basket item was not found.");
        existing.SetQuantity(quantity, title, unitPrice, currency, imageUrl);
        UpdatedOnUtc = updatedOnUtc;
    }

    public void RemoveItem(Guid productId, DateTimeOffset updatedOnUtc)
    {
        var existing = _items.FirstOrDefault(item => item.ProductId == productId)
            ?? throw new BasketDomainException("Basket item was not found.");
        _items.Remove(existing);
        UpdatedOnUtc = updatedOnUtc;
    }

    public static ShoppingBasket Restore(
        Guid customerId,
        IEnumerable<BasketItem> items,
        DateTimeOffset updatedOnUtc)
    {
        var restoredItems = items.ToArray();
        if (restoredItems.Select(item => item.ProductId).Distinct().Count() != restoredItems.Length)
        {
            throw new BasketDomainException("A restored basket cannot contain duplicate products.");
        }

        if (restoredItems.Select(item => item.Currency).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
        {
            throw new BasketDomainException("A restored basket cannot contain multiple currencies.");
        }

        var basket = new ShoppingBasket(customerId, updatedOnUtc);
        basket._items.AddRange(restoredItems);
        return basket;
    }

    private void EnsureSingleCurrency(string currency)
    {
        if (_items.Count > 0 && !_items[0].Currency.Equals(currency.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new BasketDomainException("All basket items must use the same currency.");
        }
    }
}
