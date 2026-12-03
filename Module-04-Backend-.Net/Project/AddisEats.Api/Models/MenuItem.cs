using AddisEats.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models;

public record MenuItem(
    int Id,
    int RestaurantId,
    string Name,
    string Description,
    [property: EtbAmount] decimal PriceEtb,
    string Category,
    bool IsAvailable
)
{
    public string? PhotoStoredName { get; init; }
    public string? PhotoOriginalName { get; init; }
    public string? PhotoCaption { get; init; }
}

