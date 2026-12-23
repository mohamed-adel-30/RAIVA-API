namespace Raiva.Domain.Orders;

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Packed = 2,
    Shipped = 3,
    Delivered = 4,
    Refused = 5,
    Returned = 6,
    Cancelled = 7
}
