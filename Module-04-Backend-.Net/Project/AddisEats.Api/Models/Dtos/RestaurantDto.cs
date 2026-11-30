namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Public restaurant information returned by the restaurant endpoints.
/// </summary>
public record RestaurantDto
{
    public RestaurantDto(int id, string name, string area,
        decimal deliveryFeeEtb)
    {
        Id = id;
        Name = name;
        Area = area;
        DeliveryFeeEtb = deliveryFeeEtb;
    }

    /// <summary>Unique restaurant identifier. Example: 14.</summary>
    /// <example>1</example>
    public int Id { get; init; }

    /// <summary>Restaurant display name.</summary>
    /// <example>Habesha Kitchen</example>
    public string Name { get; init; }

    /// <summary>Restaurant delivery area. Example: Bole.</summary>
    /// <example>Bole</example>
    public string Area { get; init; }

    /// <summary>Delivery fee in Ethiopian birr. Example: 45.00.</summary>
    /// <example>45.00</example>
    public decimal DeliveryFeeEtb { get; init; }
}

