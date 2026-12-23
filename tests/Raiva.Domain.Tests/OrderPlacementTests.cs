using Raiva.Domain.Catalog;
using Raiva.Domain.Common;
using Raiva.Domain.Customers;
using Raiva.Domain.Orders;
using Raiva.Domain.Shipping;

namespace Raiva.Domain.Tests;

public class OrderPlacementTests
{
    private static (Product Product, ProductVariant Variant, Customer Customer, ShippingZone Zone, ShippingAddress Address) BuildScenario()
    {
        var product = Product.Create("linen-shirt", "Linen Shirt", 800m);
        var variant = product.AddVariant("LS-WHT-L", GarmentSize.L, "White", "#FFFFFF", initialStock: 10);
        var customer = Customer.Create("Ahmed Hassan", "01012345678");
        var zone = ShippingZone.Create("CAI", "Cairo", "القاهرة", displayOrder: 1);
        zone.SetTariff(60m, 1, 2);
        zone.Activate();
        var address = ShippingAddress.Create("Ahmed Hassan", "01012345678", "Cairo", "Nasr City", "Abbas El-Akkad St");

        return (product, variant, customer, zone, address);
    }

    [Fact]
    public void OrderPlace_Snapshots_UnitPrice_And_Product_Details()
    {
        var (product, variant, customer, zone, address) = BuildScenario();

        var order = Order.Place(
            "RV-2026-000123",
            customer,
            zone,
            address,
            zone.Fee,
            [new PlaceOrderLine(product, variant.Id, 2)],
            "Call before delivery");

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentMethod.CashOnDelivery, order.PaymentMethod);
        Assert.Equal(1600m, order.Subtotal);
        Assert.Equal(60m, order.ShippingFee);
        Assert.Equal(1660m, order.Total);

        var item = Assert.Single(order.Items);
        Assert.Equal("Linen Shirt", item.ProductName);
        Assert.Equal("LS-WHT-L", item.Sku);
        Assert.Equal(GarmentSize.L, item.Size);
        Assert.Equal("White", item.Colour);
        Assert.Equal(800m, item.UnitPrice);
        Assert.Equal(1600m, item.LineTotal);

        var history = Assert.Single(order.History);
        Assert.Null(history.FromStatus);
        Assert.Equal(OrderStatus.Pending, history.ToStatus);

        product.UpdateDetails("linen-shirt-v2", "Renamed Shirt", 1200m);
        variant.ChangePrice(1500m);

        Assert.Equal("Linen Shirt", item.ProductName);
        Assert.Equal(800m, item.UnitPrice);
        Assert.Equal(1600m, item.LineTotal);
        Assert.Equal(1600m, order.Subtotal);
        Assert.Equal(1660m, order.Total);
    }

    [Fact]
    public void OrderPlace_Rejects_Inactive_Or_ZeroFee_ShippingZone()
    {
        var (product, variant, customer, _, address) = BuildScenario();
        var inactiveZone = ShippingZone.Create("ALX", "Alexandria", "الإسكندرية");

        Assert.Throws<DomainException>(() => Order.Place(
            "RV-2026-000124",
            customer,
            inactiveZone,
            address,
            0m,
            [new PlaceOrderLine(product, variant.Id, 1)]));

        Assert.Throws<DomainException>(() => inactiveZone.Activate());
    }

    [Fact]
    public void ChangeStatus_Updates_Timestamps_History_And_Applies_StockMovements()
    {
        var (product, variant, customer, zone, address) = BuildScenario();
        var order = Order.Place(
            "RV-2026-000125",
            customer,
            zone,
            address,
            zone.Fee,
            [new PlaceOrderLine(product, variant.Id, 2)]);

        StockMovements.Apply(StockEffect.Reserve, order.Items, product.GetVariant);
        Assert.Equal(2, variant.ReservedQuantity);
        Assert.Equal(8, variant.Available);

        var t1 = order.ChangeStatus(OrderStatus.Confirmed, note: "Confirmed by phone");
        Assert.Equal(new OrderTransition(OrderStatus.Pending, OrderStatus.Confirmed, StockEffect.None), t1);
        Assert.NotNull(order.ConfirmedAt);

        StockMovements.Apply(t1.Effect, order.Items, product.GetVariant);
        Assert.Equal(2, variant.ReservedQuantity);
        Assert.Equal(10, variant.StockOnHand);

        var t2 = order.ChangeStatus(OrderStatus.Packed);
        Assert.Equal(StockEffect.Commit, t2.Effect);
        Assert.NotNull(order.PackedAt);

        StockMovements.Apply(t2.Effect, order.Items, product.GetVariant);
        Assert.Equal(0, variant.ReservedQuantity);
        Assert.Equal(8, variant.StockOnHand);

        Assert.Throws<DomainException>(() => order.ChangeStatus(OrderStatus.Packed));
        Assert.Throws<DomainException>(() => order.ChangeStatus(OrderStatus.Pending));
        Assert.Equal(3, order.History.Count);
    }
}
