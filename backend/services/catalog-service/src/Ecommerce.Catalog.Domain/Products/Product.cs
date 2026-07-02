using Ecommerce.Catalog.Domain.Common;

namespace Ecommerce.Catalog.Domain.Products;

public sealed class Product
{
    public const int MaximumImages = 8;
    private readonly List<ProductImage> _images = [];

    private Product()
    {
    }

    public Product(
        Guid id,
        Guid categoryId,
        string sku,
        string title,
        string description,
        decimal price,
        string currency,
        DateTimeOffset createdOnUtc)
    {
        Id = id;
        CategoryId = categoryId;
        Sku = NormalizeSku(sku);
        SetDetails(categoryId, title, description, price, currency);
        Status = ProductStatus.Draft;
        CreatedOnUtc = createdOnUtc;
        UpdatedOnUtc = createdOnUtc;
    }

    public Guid Id { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public ProductStatus Status { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public IReadOnlyCollection<ProductImage> Images => _images.AsReadOnly();

    public void UpdateDetails(
        Guid categoryId,
        string title,
        string description,
        decimal price,
        string currency,
        DateTimeOffset updatedOnUtc)
    {
        EnsureNotArchived();
        SetDetails(categoryId, title, description, price, currency);
        UpdatedOnUtc = updatedOnUtc;
    }

    public ProductImage AddImage(string url, string altText, DateTimeOffset updatedOnUtc)
    {
        EnsureNotArchived();
        if (_images.Count >= MaximumImages)
        {
            throw new DomainException($"A product can have at most {MaximumImages} images.");
        }

        var image = new ProductImage(Guid.NewGuid(), Id, url, altText, _images.Count);
        _images.Add(image);
        UpdatedOnUtc = updatedOnUtc;
        return image;
    }

    public string RemoveImage(Guid imageId, DateTimeOffset updatedOnUtc)
    {
        EnsureNotArchived();
        if (Status == ProductStatus.Published && _images.Count == 1)
        {
            throw new DomainException("A published product must keep at least one image.");
        }

        var image = _images.FirstOrDefault(candidate => candidate.Id == imageId)
            ?? throw new DomainException("Product image was not found.");

        _images.Remove(image);
        for (var index = 0; index < _images.Count; index++)
        {
            _images[index].SetDisplayOrder(index);
        }

        UpdatedOnUtc = updatedOnUtc;
        return image.Url;
    }

    public void Publish(DateTimeOffset updatedOnUtc)
    {
        EnsureNotArchived();
        if (_images.Count == 0)
        {
            throw new DomainException("A product requires at least one image before publication.");
        }

        Status = ProductStatus.Published;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void Archive(DateTimeOffset updatedOnUtc)
    {
        Status = ProductStatus.Archived;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void RestoreToDraft(DateTimeOffset updatedOnUtc)
    {
        if (Status != ProductStatus.Archived)
        {
            throw new DomainException("Only archived products can be restored.");
        }

        Status = ProductStatus.Draft;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void EnsureCanBePermanentlyDeleted()
    {
        if (Status != ProductStatus.Archived)
        {
            throw new DomainException("A product must be archived before permanent deletion.");
        }
    }

    private void SetDetails(Guid categoryId, string title, string description, decimal price, string currency)
    {
        if (categoryId == Guid.Empty)
        {
            throw new DomainException("Category is required.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Product title is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("Product description is required.");
        }

        if (price <= 0)
        {
            throw new DomainException("Product price must be greater than zero.");
        }

        var normalizedCurrency = currency.Trim().ToUpperInvariant();
        if (normalizedCurrency.Length != 3)
        {
            throw new DomainException("Currency must use a three-letter ISO code.");
        }

        CategoryId = categoryId;
        Title = title.Trim();
        Description = description.Trim();
        Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero);
        Currency = normalizedCurrency;
    }

    private static string NormalizeSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("Product SKU is required.");
        }

        return sku.Trim().ToUpperInvariant();
    }

    private void EnsureNotArchived()
    {
        if (Status == ProductStatus.Archived)
        {
            throw new DomainException("Archived products cannot be modified.");
        }
    }
}
