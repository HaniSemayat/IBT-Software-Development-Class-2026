using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Represents one menu item inside an order response.
/// </summary>
public record OrderLineDto
{
    public OrderLineDto(int menuItemId, string name, int qty,
        decimal unitPriceEtb, decimal lineTotalEtb)
    {
        MenuItemId = menuItemId;
        Name = name;
        Qty = qty;
        UnitPriceEtb = unitPriceEtb;
        LineTotalEtb = lineTotalEtb;
    }

    /// <summary>Unique identifier of the menu item.</summary>
    /// <example>1</example>
    public int MenuItemId { get; init; }

    /// <summary>Name of the ordered menu item.</summary>
    /// <example>Special Firfir</example>
    public string Name { get; init; }

    /// <summary>Number of units ordered.</summary>
    /// <example>2</example>
    public int Qty { get; init; }

    /// <summary>Price of one unit in Ethiopian birr.</summary>
    /// <example>180.00</example>
    public decimal UnitPriceEtb { get; init; }

    /// <summary>Total price for this line in Ethiopian birr.</summary>
    /// <example>360.00</example>
    public decimal LineTotalEtb { get; init; }
}

/// <summary>
/// Represents a complete customer order, including its items,
/// delivery information, calculated prices, and current status.
/// </summary>
public record OrderDto
{
    public OrderDto(int id, int restaurantId, string area, string phone,
        IReadOnlyList<OrderLineDto> items, decimal subtotalEtb,
        decimal deliveryFeeEtb, decimal totalEtb, bool isScheduled,
        DateTime? scheduledFor, OrderStatus status, string? notes)
    {
        Id = id;
        RestaurantId = restaurantId;
        Area = area;
        Phone = phone;
        Items = items;
        SubtotalEtb = subtotalEtb;
        DeliveryFeeEtb = deliveryFeeEtb;
        TotalEtb = totalEtb;
        IsScheduled = isScheduled;
        ScheduledFor = scheduledFor;
        Status = status;
        Notes = notes;
    }

    /// <summary>Unique identifier of the order.</summary>
    /// <example>1</example>
    public int Id { get; init; }

    /// <summary>Identifier of the restaurant receiving the order.</summary>
    /// <example>14</example>
    public int RestaurantId { get; init; }

    /// <summary>Delivery area, such as Bole or Piassa.</summary>
    /// <example>Bole</example>
    public string Area { get; init; }

    /// <summary>Customer contact number. Treat this as personal information.</summary>
    /// <example>0911000000</example>
    public string Phone { get; init; }

    /// <summary>Menu items and quantities included in the order.</summary>
    /// <example>[{"menuItemId":1,"name":"Special Firfir","qty":2,"unitPriceEtb":180.00,"lineTotalEtb":360.00}]</example>
    public IReadOnlyList<OrderLineDto> Items { get; init; }

    /// <summary>Calculated cost of all order items in Ethiopian birr.</summary>
    /// <example>360.00</example>
    public decimal SubtotalEtb { get; init; }

    /// <summary>Restaurant delivery fee in Ethiopian birr.</summary>
    /// <example>45.00</example>
    public decimal DeliveryFeeEtb { get; init; }

    /// <summary>Final server-calculated order amount in Ethiopian birr.</summary>
    /// <example>405.00</example>
    public decimal TotalEtb { get; init; }

    /// <summary>Indicates whether the order is scheduled for later.</summary>
    /// <example>false</example>
    public bool IsScheduled { get; init; }

    /// <summary>Scheduled delivery date and time, when applicable.</summary>
    /// <example>null</example>
    public DateTime? ScheduledFor { get; init; }

    /// <summary>Current order status.</summary>
    /// <example>Placed</example>
    public OrderStatus Status { get; init; }

    /// <summary>Optional customer delivery instructions.</summary>
    /// <example>Seed order</example>
    public string? Notes { get; init; }
}

public static class OrderMapping
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto(
            order.Id,
            order.RestaurantId,
            order.Area,
            order.Phone,
            order.Items.Select(item => new OrderLineDto(
                item.MenuItemId,
                item.Name,
                item.Qty,
                item.UnitPriceEtb,
                item.LineTotalEtb
            )).ToList(),
            order.SubtotalEtb,
            order.DeliveryFeeEtb,
            order.TotalEtb,
            order.IsScheduled,
            order.ScheduledFor,
            order.Status,
            order.Notes
        );
    }
}

