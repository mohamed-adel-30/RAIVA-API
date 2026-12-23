using Raiva.Domain.Catalog;
using Raiva.Domain.Common;

namespace Raiva.Domain.Orders;

public class OrderItem : Entity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid VariantId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public GarmentSize Size { get; private set; }
    public string Colour { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    private OrderItem()
    {
    }

    internal OrderItem(
        Guid orderId,
        Guid productId,
        Guid variantId,
        string productName,
        string sku,
        GarmentSize size,
        string colour,
        decimal unitPrice,
        int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Order item quantity must be positive.");
        }

        if (unitPrice <= 0m)
        {
            throw new DomainException("Order item unit price must be greater than zero.");
        }

        OrderId = orderId;
        ProductId = productId;
        VariantId = variantId;
        ProductName = productName;
        Sku = sku;
        Size = size;
        Colour = colour;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
