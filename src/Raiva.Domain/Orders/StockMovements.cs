using Raiva.Domain.Catalog;

namespace Raiva.Domain.Orders;

public static class StockMovements
{
    public static void Apply(
        StockEffect effect,
        IEnumerable<OrderItem> items,
        Func<Guid, ProductVariant> resolveVariant)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(resolveVariant);

        if (effect == StockEffect.None)
        {
            return;
        }

        foreach (var item in items)
        {
            var variant = resolveVariant(item.VariantId);

            switch (effect)
            {
                case StockEffect.Reserve:
                    variant.Reserve(item.Quantity);
                    break;
                case StockEffect.Release:
                    variant.Release(item.Quantity);
                    break;
                case StockEffect.Commit:
                    variant.Commit(item.Quantity);
                    break;
                case StockEffect.Restock:
                    variant.Restock(item.Quantity);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(effect), effect, "Unsupported stock effect.");
            }
        }
    }
}
