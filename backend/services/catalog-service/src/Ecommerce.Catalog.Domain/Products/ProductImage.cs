using Ecommerce.Catalog.Domain.Common;

namespace Ecommerce.Catalog.Domain.Products;

public sealed class ProductImage
{
    private ProductImage()
    {
    }

    internal ProductImage(Guid id, Guid productId, string url, string altText, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new DomainException("Image URL is required.");
        }

        Id = id;
        ProductId = productId;
        Url = url.Trim();
        AltText = altText.Trim();
        DisplayOrder = displayOrder;
    }

    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string AltText { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }

    internal void SetDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
    }
}
