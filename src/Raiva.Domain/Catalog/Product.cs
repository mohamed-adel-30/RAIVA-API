using Raiva.Domain.Common;

namespace Raiva.Domain.Catalog;

public class Product : AggregateRoot
{
    private readonly List<ProductVariant> _variants = [];
    private readonly List<ProductImage> _images = [];

    public string Slug { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? NameAr { get; private set; }
    public string? ShortDescription { get; private set; }
    public string? Description { get; private set; }
    public string? DescriptionAr { get; private set; }
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();
    public IReadOnlyCollection<ProductImage> Images => _images.AsReadOnly();

    private Product()
    {
    }

    public static Product Create(
        string slug,
        string name,
        decimal price,
        string? nameAr = null,
        string? shortDescription = null,
        string? description = null,
        string? descriptionAr = null)
    {
        ValidateSlug(slug);
        ValidateName(name);
        ValidatePrice(price);

        var now = DateTimeOffset.UtcNow;

        return new Product
        {
            Slug = slug,
            Name = name.Trim(),
            NameAr = nameAr?.Trim(),
            ShortDescription = shortDescription?.Trim(),
            Description = description?.Trim(),
            DescriptionAr = descriptionAr?.Trim(),
            Price = price,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void UpdateDetails(
        string slug,
        string name,
        decimal price,
        string? nameAr = null,
        string? shortDescription = null,
        string? description = null,
        string? descriptionAr = null)
    {
        ValidateSlug(slug);
        ValidateName(name);
        ValidatePrice(price);

        Slug = slug;
        Name = name.Trim();
        NameAr = nameAr?.Trim();
        ShortDescription = shortDescription?.Trim();
        Description = description?.Trim();
        DescriptionAr = descriptionAr?.Trim();
        Price = price;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public ProductVariant AddVariant(
        string sku,
        GarmentSize size,
        string colour,
        string? colourHex,
        int initialStock,
        decimal? priceOverride = null)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("Variant SKU must not be empty.");
        }

        var trimmedSku = sku.Trim();
        if (_variants.Any(v => string.Equals(v.Sku, trimmedSku, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException($"A variant with SKU '{trimmedSku}' already exists on product '{Slug}'.");
        }

        var variant = new ProductVariant(Id, trimmedSku, size, colour, colourHex, initialStock, priceOverride);
        _variants.Add(variant);
        UpdatedAt = DateTimeOffset.UtcNow;
        return variant;
    }

    public ProductImage AddImage(string url, string? altText = null, bool isPrimary = false)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new DomainException("Image URL must not be empty.");
        }

        if (isPrimary)
        {
            foreach (var existing in _images)
            {
                existing.SetPrimary(false);
            }
        }

        var image = new ProductImage(Id, url.Trim(), altText?.Trim(), _images.Count, isPrimary);
        _images.Add(image);
        UpdatedAt = DateTimeOffset.UtcNow;
        return image;
    }

    public void SetPrimaryImage(Guid imageId)
    {
        var target = _images.FirstOrDefault(i => i.Id == imageId)
            ?? throw new DomainException($"Image '{imageId}' was not found on product '{Slug}'.");

        foreach (var image in _images)
        {
            image.SetPrimary(image.Id == target.Id);
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public ProductVariant GetVariant(Guid id)
    {
        return _variants.FirstOrDefault(v => v.Id == id)
            ?? throw new DomainException($"Variant '{id}' was not found on product '{Slug}'.");
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void ValidateSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new DomainException("Product slug must not be empty.");
        }

        if (slug != slug.Trim() || slug.Any(char.IsWhiteSpace) || slug.Any(char.IsUpper))
        {
            throw new DomainException("Product slug must be lowercase and contain no whitespace.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name must not be empty.");
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0m)
        {
            throw new DomainException("Product price must be greater than zero.");
        }
    }
}
