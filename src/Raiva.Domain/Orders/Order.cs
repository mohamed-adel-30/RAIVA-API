using Raiva.Domain.Common;
using Raiva.Domain.Customers;
using Raiva.Domain.Shipping;

namespace Raiva.Domain.Orders;

public class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];
    private readonly List<OrderStatusHistory> _history = [];

    public string OrderNumber { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; private set; } = PaymentMethod.CashOnDelivery;
    public decimal Subtotal { get; private set; }
    public decimal ShippingFee { get; private set; }
    public decimal Total { get; private set; }
    public Guid ShippingZoneId { get; private set; }
    public ShippingAddress ShippingAddress { get; private set; } = null!;
    public string? CustomerNote { get; private set; }
    public string? InternalNote { get; private set; }
    public string? BostaTrackingNumber { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }
    public DateTimeOffset? PackedAt { get; private set; }
    public DateTimeOffset? ShippedAt { get; private set; }
    public DateTimeOffset? DeliveredAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public IReadOnlyCollection<OrderStatusHistory> History => _history.AsReadOnly();

    private Order()
    {
    }

    public static Order Place(
        string orderNumber,
        Customer customer,
        ShippingZone zone,
        ShippingAddress address,
        decimal shippingFee,
        IEnumerable<PlaceOrderLine> lines,
        string? customerNote = null)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
        {
            throw new DomainException("Order number must not be empty.");
        }

        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(address);
        ArgumentNullException.ThrowIfNull(lines);

        if (!zone.IsActive || zone.Fee <= 0m)
        {
            throw new DomainException($"Shipping zone '{zone.Name}' is unavailable.");
        }

        if (shippingFee < 0m)
        {
            throw new DomainException("Shipping fee cannot be negative.");
        }

        var lineList = lines.ToList();
        if (lineList.Count == 0)
        {
            throw new DomainException("An order must contain at least one item.");
        }

        var now = DateTimeOffset.UtcNow;

        var order = new Order
        {
            OrderNumber = orderNumber.Trim(),
            CustomerId = customer.Id,
            Customer = customer,
            Status = OrderStatus.Pending,
            PaymentMethod = PaymentMethod.CashOnDelivery,
            ShippingZoneId = zone.Id,
            ShippingAddress = address,
            ShippingFee = shippingFee,
            CustomerNote = string.IsNullOrWhiteSpace(customerNote) ? null : customerNote.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        foreach (var line in lineList)
        {
            if (line.Product is null)
            {
                throw new DomainException("Order line product must not be null.");
            }

            if (!line.Product.IsActive)
            {
                throw new DomainException($"Product '{line.Product.Name}' is not active.");
            }

            if (line.Quantity <= 0)
            {
                throw new DomainException("Order line quantity must be positive.");
            }

            var variant = line.Product.GetVariant(line.VariantId);
            if (!variant.IsActive)
            {
                throw new DomainException($"Variant '{variant.Sku}' is not active.");
            }

            var unitPrice = variant.UnitPriceFor(line.Product.Price);

            order._items.Add(new OrderItem(
                order.Id,
                line.Product.Id,
                variant.Id,
                line.Product.Name,
                variant.Sku,
                variant.Size,
                variant.Colour,
                unitPrice,
                line.Quantity));
        }

        order.Subtotal = order._items.Sum(i => i.LineTotal);
        order.Total = order.Subtotal + order.ShippingFee;
        order._history.Add(new OrderStatusHistory(
            order.Id,
            fromStatus: null,
            toStatus: OrderStatus.Pending,
            changedByAdminUserId: null,
            note: "Order placed",
            changedAt: now));

        return order;
    }

    public OrderTransition ChangeStatus(OrderStatus to, Guid? adminUserId = null, string? note = null)
    {
        if (Status == to)
        {
            throw new DomainException($"Order '{OrderNumber}' is already in status {to}.");
        }

        OrderStateMachine.EnsureCanTransition(Status, to);

        var from = Status;
        var effect = OrderStateMachine.EffectOf(from, to);
        var now = DateTimeOffset.UtcNow;

        Status = to;
        UpdatedAt = now;

        switch (to)
        {
            case OrderStatus.Confirmed:
                ConfirmedAt = now;
                break;
            case OrderStatus.Packed:
                PackedAt = now;
                break;
            case OrderStatus.Shipped:
                ShippedAt = now;
                break;
            case OrderStatus.Delivered:
                DeliveredAt = now;
                ClosedAt = now;
                break;
            case OrderStatus.Returned:
            case OrderStatus.Cancelled:
                ClosedAt = now;
                break;
        }

        _history.Add(new OrderStatusHistory(Id, from, to, adminUserId, note, now));

        return new OrderTransition(from, to, effect);
    }

    public void SetTrackingNumber(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new DomainException("Tracking number must not be empty.");
        }

        BostaTrackingNumber = number.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetInternalNote(string? note)
    {
        InternalNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
