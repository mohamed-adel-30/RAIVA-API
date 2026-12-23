using Raiva.Domain.Catalog;

namespace Raiva.Domain.Orders;

public readonly record struct PlaceOrderLine(Product Product, Guid VariantId, int Quantity);
