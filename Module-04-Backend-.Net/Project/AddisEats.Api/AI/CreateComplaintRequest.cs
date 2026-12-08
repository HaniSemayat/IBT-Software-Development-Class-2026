using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.AI;

public sealed class CreateComplaintRequest
{
    [Required]
    [StringLength(2000, MinimumLength = 5)]
    public string Text { get; set; } = "";
}
