using Raiva.Domain.Common;

namespace Raiva.Domain.Catalog;

public class ProductVariant : Entity
{
    public Guid ProductId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public GarmentSize Size { get; private set; }
    public string Colour { get; private set; } = string.Empty;
    public string? ColourHex { get; private set; }
    public decimal? PriceOverride { get; private set; }
    public int StockOnHand { get; private set; }
    public int ReservedQuantity { get; private set; }
    public bool IsActive { get; private set; }

    public int Available => StockOnHand - ReservedQuantity;

    private ProductVariant()
    {
    }

    internal ProductVariant(
        Guid productId,
        string sku,
        GarmentSize size,
        string colour,
        string? colourHex,
        int initialStock,
        decimal? priceOverride)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("Variant SKU must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(colour))
        {
            throw new DomainException("Variant colour must not be empty.");
        }

        if (initialStock < 0)
        {
            throw new DomainException("Initial stock cannot be negative.");
        }

        if (priceOverride is <= 0m)
        {
            throw new DomainException("Price override must be greater than zero.");
        }

        ProductId = productId;
        Sku = sku.Trim();
        Size = size;
        Colour = colour.Trim();
        ColourHex = string.IsNullOrWhiteSpace(colourHex) ? null : colourHex.Trim();
        StockOnHand = initialStock;
        ReservedQuantity = 0;
        PriceOverride = priceOverride;
        IsActive = true;
    }

    public decimal UnitPriceFor(decimal productPrice) => PriceOverride ?? productPrice;

    public void Reserve(int qty)
    {
        if (qty <= 0)
        {
            throw new DomainException("Reserve quantity must be positive.");
        }

        if (qty > Available)
        {
            throw new DomainException(
                $"Cannot reserve {qty} unit(s) of SKU '{Sku}'; only {Available} available.");
        }

        ReservedQuantity += qty;
    }

    public void Release(int qty)
    {
        if (qty <= 0)
        {
            throw new DomainException("Release quantity must be positive.");
        }

        if (ReservedQuantity - qty < 0)
        {
            throw new DomainException(
                $"Cannot release {qty} unit(s) of SKU '{Sku}'; only {ReservedQuantity} reserved.");
        }

        ReservedQuantity -= qty;
    }

    public void Commit(int qty)
    {
        if (qty <= 0)
        {
            throw new DomainException("Commit quantity must be positive.");
        }

        if (ReservedQuantity - qty < 0)
        {
            throw new DomainException(
                $"Cannot commit {qty} unit(s) of SKU '{Sku}'; only {ReservedQuantity} reserved.");
        }

        if (StockOnHand - qty < 0)
        {
            throw new DomainException(
                $"Cannot commit {qty} unit(s) of SKU '{Sku}'; only {StockOnHand} on hand.");
        }

        ReservedQuantity -= qty;
        StockOnHand -= qty;
    }

    public void Restock(int qty)
    {
        if (qty <= 0)
        {
            throw new DomainException("Restock quantity must be positive.");
        }

        StockOnHand += qty;
    }

    public void SetStockOnHand(int count)
    {
        if (count < 0)
        {
            throw new DomainException("Stock on hand cannot be negative.");
        }

        if (count < ReservedQuantity)
        {
            throw new DomainException(
                $"Stock on hand ({count}) cannot be less than reserved quantity ({ReservedQuantity}) for SKU '{Sku}'.");
        }

        StockOnHand = count;
    }

    public void ChangePrice(decimal? priceOverride)
    {
        if (priceOverride is <= 0m)
        {
            throw new DomainException("Price override must be greater than zero.");
        }

        PriceOverride = priceOverride;
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
