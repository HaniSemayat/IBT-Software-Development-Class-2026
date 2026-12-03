using AddisEats.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// One menu item and its requested quantity in a new order.
/// </summary>
public class OrderLineRequest
{
    /// <summary>Existing menu item identifier. Must be positive.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue,
        ErrorMessage = "MenuItemId must be a positive integer.")]
    public int MenuItemId { get; set; }

    /// <summary>Number of units requested. Allowed range: 1 to 50.</summary>
    /// <example>2</example>
    [Range(1, 50,
        ErrorMessage = "Each item quantity must be between 1 and 50.")]
    public int Qty { get; set; }
}

/// <summary>
/// Customer information and requested items used to create an order.
/// Monetary totals and menu prices are calculated by the server.
/// </summary>
public class CreateOrderRequest : IValidatableObject
{
    /// <summary>Identifier of an existing restaurant. Example: 14.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue,
        ErrorMessage = "Select a valid restaurant.")]
    public int RestaurantId { get; set; }

    /// <summary>Supported Addis Ababa delivery area. Example: Bole.</summary>
    /// <example>Bole</example>
    [Required(ErrorMessage = "A delivery area is required.")]
    [StringLength(60, MinimumLength = 2,
        ErrorMessage = "Area must contain between 2 and 60 characters.")]
    [RegularExpression(
        "^(Bole|Piassa|Kazanchis|Megenagna)$",
        ErrorMessage = "Choose a supported delivery area.")]
    public string Area { get; set; } = "";

    /// <summary>Customer's Ethiopian mobile number.</summary>
    /// <example>0911000000</example>
    [Required(ErrorMessage = "A customer phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    /// <summary>At least one menu item with a valid quantity is required.</summary>
    /// <example>[{"menuItemId":1,"qty":2}]</example>
    [Required(ErrorMessage = "An order must contain at least one item.")]
    [MinLength(1, ErrorMessage = "An order must contain at least one item.")]
    [MaxLength(50, ErrorMessage = "An order cannot contain more than 50 different items.")]
    public List<OrderLineRequest> Items { get; set; } = new();

    /// <summary>Optional delivery instructions, up to 300 characters.</summary>
    /// <example>Leave at reception.</example>
    [StringLength(300,
        ErrorMessage = "Notes cannot exceed 300 characters.")]
    public string? Notes { get; set; }

    /// <summary>Set true when requesting a scheduled order.</summary>
    /// <example>false</example>
    public bool IsScheduled { get; set; }

    /// <summary>Required delivery date and time when IsScheduled is true.</summary>
    /// <example>null</example>
    public DateTime? ScheduledFor { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (IsScheduled && ScheduledFor is null)
        {
            yield return new ValidationResult(
                "A scheduled order must include a delivery time.",
                new[] { nameof(ScheduledFor) });
        }

        if (!IsScheduled && ScheduledFor is not null)
        {
            yield return new ValidationResult(
                "ScheduledFor can only be supplied for a scheduled order.",
                new[] { nameof(ScheduledFor) });
        }
    }
}

/// <summary>
/// Request to change an existing order's status.
/// </summary>
public class UpdateOrderStatusRequest
{
    /// <summary>
    /// New status: Placed, Preparing, Ready, Delivered, or Cancelled.
    /// </summary>
    /// <example>Preparing</example>
    [Required(ErrorMessage = "An order status is required.")]
    [RegularExpression(
        "^(Placed|Preparing|Ready|Delivered|Cancelled)$",
        ErrorMessage = "Choose a supported order status.")]
    public string Status { get; set; } = "";
}


