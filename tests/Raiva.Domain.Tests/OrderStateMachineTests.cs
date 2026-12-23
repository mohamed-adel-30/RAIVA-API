using Raiva.Domain.Common;
using Raiva.Domain.Orders;

namespace Raiva.Domain.Tests;

public class OrderStateMachineTests
{
    private static readonly Dictionary<(OrderStatus From, OrderStatus To), StockEffect> LegalTransitions = new()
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

    public static IEnumerable<object[]> AllStatusPairs()
    {
        var statuses = Enum.GetValues<OrderStatus>();
        foreach (var from in statuses)
        {
            foreach (var to in statuses)
            {
                yield return [from, to];
            }
        }
    }

    [Theory]
    [MemberData(nameof(AllStatusPairs))]
    public void Every_StatusPair_Matches_TransitionTable(OrderStatus from, OrderStatus to)
    {
        var isLegal = LegalTransitions.TryGetValue((from, to), out var expectedEffect);

        Assert.Equal(isLegal, OrderStateMachine.CanTransition(from, to));

        if (isLegal)
        {
            OrderStateMachine.EnsureCanTransition(from, to);
            Assert.Equal(expectedEffect, OrderStateMachine.EffectOf(from, to));
        }
        else
        {
            Assert.Throws<DomainException>(() => OrderStateMachine.EnsureCanTransition(from, to));
            Assert.Throws<DomainException>(() => OrderStateMachine.EffectOf(from, to));
        }
    }

    [Fact]
    public void TransitionTable_Has_Exact_Counts()
    {
        var allPairs = AllStatusPairs().Count();
        Assert.Equal(64, allPairs);
        Assert.Equal(9, LegalTransitions.Count);
        Assert.Equal(55, allPairs - LegalTransitions.Count);
    }

    [Theory]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Returned)]
    [InlineData(OrderStatus.Cancelled)]
    public void TerminalStatuses_Have_No_Outgoing_Transitions(OrderStatus status)
    {
        Assert.True(OrderStateMachine.IsTerminal(status));
        Assert.Empty(OrderStateMachine.AllowedFrom(status));

        foreach (var target in Enum.GetValues<OrderStatus>())
        {
            Assert.False(OrderStateMachine.CanTransition(status, target));
            Assert.Throws<DomainException>(() => OrderStateMachine.EnsureCanTransition(status, target));
        }
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Packed)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Refused)]
    public void NonTerminalStatuses_Are_Not_Marked_Terminal(OrderStatus status)
    {
        Assert.False(OrderStateMachine.IsTerminal(status));
        Assert.NotEmpty(OrderStateMachine.AllowedFrom(status));
    }

    [Theory]
    [InlineData(OrderStatus.Refused, true)]
    [InlineData(OrderStatus.Returned, true)]
    [InlineData(OrderStatus.Cancelled, true)]
    [InlineData(OrderStatus.Pending, false)]
    [InlineData(OrderStatus.Confirmed, false)]
    [InlineData(OrderStatus.Packed, false)]
    [InlineData(OrderStatus.Shipped, false)]
    [InlineData(OrderStatus.Delivered, false)]
    public void IsLost_Matches_Expected_Statuses(OrderStatus status, bool expected)
    {
        Assert.Equal(expected, OrderStateMachine.IsLost(status));
    }
}
