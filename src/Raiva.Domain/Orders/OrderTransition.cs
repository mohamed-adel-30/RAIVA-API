namespace Raiva.Domain.Orders;

public readonly record struct OrderTransition(OrderStatus From, OrderStatus To, StockEffect Effect);
