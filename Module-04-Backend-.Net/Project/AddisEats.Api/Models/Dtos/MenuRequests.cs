using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models.Dtos;

public class CreateMenuItemRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal PriceEtb { get; set; }

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}

public sealed class UpdateMenuItemRequest : CreateMenuItemRequest
{
}