using Raiva.Domain.Catalog;
using Raiva.Domain.Common;

namespace Raiva.Domain.Tests;

public class ProductVariantStockTests
{
    private static ProductVariant CreateVariant(int initialStock = 10, decimal? priceOverride = null)
    {
        var product = Product.Create("classic-tee", "Classic Tee", 500m);
        return product.AddVariant("CT-BLK-M", GarmentSize.M, "Black", "#000000", initialStock, priceOverride);
    }

    [Fact]
    public void Reserve_Commit_Release_Restock_Keep_Counters_Consistent()
    {
        var variant = CreateVariant(initialStock: 10);

        Assert.Equal(10, variant.StockOnHand);
        Assert.Equal(0, variant.ReservedQuantity);
        Assert.Equal(10, variant.Available);

        variant.Reserve(4);
        Assert.Equal(10, variant.StockOnHand);
        Assert.Equal(4, variant.ReservedQuantity);
        Assert.Equal(6, variant.Available);

        variant.Release(1);
        Assert.Equal(10, variant.StockOnHand);
        Assert.Equal(3, variant.ReservedQuantity);
        Assert.Equal(7, variant.Available);

        variant.Commit(3);
        Assert.Equal(7, variant.StockOnHand);
        Assert.Equal(0, variant.ReservedQuantity);
        Assert.Equal(7, variant.Available);

        variant.Restock(5);
        Assert.Equal(12, variant.StockOnHand);
        Assert.Equal(0, variant.ReservedQuantity);
        Assert.Equal(12, variant.Available);
    }

    [Fact]
    public void Reserve_Throws_When_Exceeding_Available_Or_NonPositive()
    {
        var variant = CreateVariant(initialStock: 5);
        variant.Reserve(3);

        Assert.Throws<DomainException>(() => variant.Reserve(0));
        Assert.Throws<DomainException>(() => variant.Reserve(-1));
        Assert.Throws<DomainException>(() => variant.Reserve(3));

        Assert.Equal(5, variant.StockOnHand);
        Assert.Equal(3, variant.ReservedQuantity);
        Assert.Equal(2, variant.Available);
    }

    [Fact]
    public void Release_Throws_When_Would_Push_Reserved_Negative()
    {
        var variant = CreateVariant(initialStock: 5);
        variant.Reserve(2);

        Assert.Throws<DomainException>(() => variant.Release(0));
        Assert.Throws<DomainException>(() => variant.Release(-2));
        Assert.Throws<DomainException>(() => variant.Release(3));

        Assert.Equal(5, variant.StockOnHand);
        Assert.Equal(2, variant.ReservedQuantity);
    }

    [Fact]
    public void Commit_Throws_When_Would_Push_Reserved_Or_OnHand_Negative()
    {
        var variant = CreateVariant(initialStock: 5);
        variant.Reserve(2);

        Assert.Throws<DomainException>(() => variant.Commit(0));
        Assert.Throws<DomainException>(() => variant.Commit(-1));
        Assert.Throws<DomainException>(() => variant.Commit(3));

        Assert.Equal(5, variant.StockOnHand);
        Assert.Equal(2, variant.ReservedQuantity);
    }

    [Fact]
    public void Restock_And_SetStockOnHand_Validate_Bounds()
    {
        var variant = CreateVariant(initialStock: 5);
        variant.Reserve(3);

        Assert.Throws<DomainException>(() => variant.Restock(0));
        Assert.Throws<DomainException>(() => variant.Restock(-3));
        Assert.Throws<DomainException>(() => variant.SetStockOnHand(-1));
        Assert.Throws<DomainException>(() => variant.SetStockOnHand(2));

        variant.SetStockOnHand(3);
        Assert.Equal(3, variant.StockOnHand);
        Assert.Equal(3, variant.ReservedQuantity);
        Assert.Equal(0, variant.Available);
    }

    [Fact]
    public void UnitPriceFor_Returns_Override_When_Present_Else_ProductPrice()
    {
        var withOverride = CreateVariant(priceOverride: 650m);
        var withoutOverride = CreateVariant(priceOverride: null);

        Assert.Equal(650m, withOverride.UnitPriceFor(500m));
        Assert.Equal(500m, withoutOverride.UnitPriceFor(500m));
    }
}
