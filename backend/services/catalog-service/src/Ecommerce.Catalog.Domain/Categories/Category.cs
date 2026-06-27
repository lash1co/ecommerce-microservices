using Ecommerce.Catalog.Domain.Common;

namespace Ecommerce.Catalog.Domain.Categories;

public sealed class Category
{
    private Category()
    {
    }

    public Category(Guid id, string name, string slug, DateTimeOffset createdOnUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Category name is required.");
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new DomainException("Category slug is required.");
        }

        Id = id;
        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        CreatedOnUtc = createdOnUtc;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public DateTimeOffset CreatedOnUtc { get; private set; }
}
