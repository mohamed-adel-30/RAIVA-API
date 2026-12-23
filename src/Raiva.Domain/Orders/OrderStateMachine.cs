using Raiva.Domain.Common;

namespace Raiva.Domain.Orders;

public static class OrderStateMachine
{
    private static readonly Dictionary<(OrderStatus From, OrderStatus To), StockEffect> Transitions = new()
    {
        [(OrderStatus.Pending, OrderStatus.Confirmed)] = StockEffect.None,
        [(OrderStatus.Pending, OrderStatus.Cancelled)] = StockEffect.Release,
        [(OrderStatus.Confirmed, OrderStatus.Packed)] = StockEffect.Commit,
        [(OrderStatus.Confirmed, OrderStatus.Cancelled)] = StockEffect.Release,
        [(OrderStatus.Packed, OrderStatus.Shipped)] = StockEffect.None,
        [(OrderStatus.Packed, OrderStatus.Cancelled)] = StockEffect.Restock,
        [(OrderStatus.Shipped, OrderStatus.Delivered)] = StockEffect.None,
        [(OrderStatus.Shipped, OrderStatus.Refused)] = StockEffect.None,
        [(OrderStatus.Refused, OrderStatus.Returned)] = StockEffect.Restock
    };

    private static readonly HashSet<OrderStatus> TerminalStatuses =
    [
        OrderStatus.Delivered,
        OrderStatus.Returned,
        OrderStatus.Cancelled
    ];

    private static readonly HashSet<OrderStatus> LostStatuses =
    [
        OrderStatus.Refused,
        OrderStatus.Returned,
        OrderStatus.Cancelled
    ];

    public static bool CanTransition(OrderStatus from, OrderStatus to)
    {
        if (from == to)
        {
            return false;
        }

        return Transitions.ContainsKey((from, to));
    }

    public static StockEffect EffectOf(OrderStatus from, OrderStatus to)
    {
        if (from == to || !Transitions.TryGetValue((from, to), out var effect))
        {
            throw new DomainException($"Illegal order status transition from {from} to {to}.");
        }

        return effect;
    }

    public static void EnsureCanTransition(OrderStatus from, OrderStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new DomainException($"Illegal order status transition from {from} to {to}.");
        }
    }

    public static IReadOnlyCollection<OrderStatus> AllowedFrom(OrderStatus from)
    {
        return Transitions
            .Where(pair => pair.Key.From == from)
            .Select(pair => pair.Key.To)
            .ToArray();
    }

    public static bool IsTerminal(OrderStatus status) => TerminalStatuses.Contains(status);

    public static bool IsLost(OrderStatus status) => LostStatuses.Contains(status);
}
