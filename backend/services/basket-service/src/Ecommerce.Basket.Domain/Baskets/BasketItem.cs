using Ecommerce.Basket.Domain.Common;

namespace Ecommerce.Basket.Domain.Baskets;

public sealed class BasketItem
{
    public const int MaximumQuantity = 99;

    public BasketItem(
        Guid productId,
        string title,
        decimal unitPrice,
        string currency,
        string? imageUrl,
        int quantity)
    {
        Validate(productId, title, unitPrice, currency, quantity);
        ProductId = productId;
        Title = title.Trim();
        UnitPrice = decimal.Round(unitPrice, 2, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
        ImageUrl = imageUrl;
        Quantity = quantity;
    }

    public Guid ProductId { get; private set; }
    public string Title { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string Currency { get; private set; }
    public string? ImageUrl { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    internal void Increase(
        int quantity,
        string title,
        decimal unitPrice,
        string currency,
        string? imageUrl)
    {
        if (quantity <= 0 || Quantity + (long)quantity > MaximumQuantity)
        {
            throw new BasketDomainException($"Item quantity must be between 1 and {MaximumQuantity}.");
        }

        SetQuantity(Quantity + quantity, title, unitPrice, currency, imageUrl);
    }

    internal void SetQuantity(
        int quantity,
        string title,
        decimal unitPrice,
        string currency,
        string? imageUrl)
    {
        Validate(ProductId, title, unitPrice, currency, quantity);
        Quantity = quantity;
        Title = title.Trim();
        UnitPrice = decimal.Round(unitPrice, 2, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
        ImageUrl = imageUrl;
    }

    private static void Validate(
        Guid productId,
        string title,
        decimal unitPrice,
        string currency,
        int quantity)
    {
        if (productId == Guid.Empty || string.IsNullOrWhiteSpace(title))
        {
            throw new BasketDomainException("A basket item requires a product and title.");
        }

        if (unitPrice <= 0)
        {
            throw new BasketDomainException("A basket item requires a positive price.");
        }

        if (currency.Trim().Length != 3)
        {
            throw new BasketDomainException("Currency must use a three-letter ISO code.");
        }

        if (quantity is < 1 or > MaximumQuantity)
        {
            throw new BasketDomainException($"Item quantity must be between 1 and {MaximumQuantity}.");
        }
    }
}
