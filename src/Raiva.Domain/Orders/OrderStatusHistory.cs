using Raiva.Domain.Common;

namespace Raiva.Domain.Orders;

public class OrderStatusHistory : Entity
{
    public Guid OrderId { get; private set; }
    public OrderStatus? FromStatus { get; private set; }
    public OrderStatus ToStatus { get; private set; }
    public Guid? ChangedByAdminUserId { get; private set; }
    public string? Note { get; private set; }
    public DateTimeOffset ChangedAt { get; private set; }

    private OrderStatusHistory()
    {
    }

    internal OrderStatusHistory(
        Guid orderId,
        OrderStatus? fromStatus,
        OrderStatus toStatus,
        Guid? changedByAdminUserId,
        string? note,
        DateTimeOffset changedAt)
    {
        OrderId = orderId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        ChangedByAdminUserId = changedByAdminUserId;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ChangedAt = changedAt;
    }
}
