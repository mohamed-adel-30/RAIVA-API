namespace Raiva.Domain.Orders;

public enum StockEffect
{
    None = 0,
    Reserve = 1,
    Release = 2,
    Commit = 3,
    Restock = 4
}
