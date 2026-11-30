using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Public menu item information returned by a restaurant menu endpoint.
/// </summary>
public record MenuItemDto
{
    public MenuItemDto(int id, string name, string description,
        decimal priceEtb, string category, bool isAvailable)
    {
        Id = id;
        Name = name;
        Description = description;
        PriceEtb = priceEtb;
        Category = category;
        IsAvailable = isAvailable;
    }

    /// <summary>Unique menu item identifier.</summary>
    /// <example>1</example>
    public int Id { get; init; }

    /// <summary>Display name of the menu item.</summary>
    /// <example>Special Firfir</example>
    public string Name { get; init; }

    /// <summary>Description of the menu item.</summary>
    /// <example>Traditional Ethiopian breakfast dish</example>
    public string Description { get; init; }

    /// <summary>Current menu item price in Ethiopian birr.</summary>
    /// <example>180.00</example>
    public decimal PriceEtb { get; init; }

    /// <summary>Menu category, such as Main or Beverage.</summary>
    /// <example>Breakfast</example>
    public string Category { get; init; }

    /// <summary>Indicates whether customers can currently order this item.</summary>
    /// <example>true</example>
    public bool IsAvailable { get; init; }
}

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant restaurant)
    {
        return new RestaurantDto(
            restaurant.Id,
            restaurant.Name,
            restaurant.Area,
            restaurant.DeliveryFeeEtb
        );
    }
}

public static class MenuMapping
{
    public static MenuItemDto ToDto(this MenuItem item)
    {
        return new MenuItemDto(
            item.Id,
            item.Name,
            item.Description,
            item.PriceEtb,
            item.Category,
            item.IsAvailable
        );
    }
}

