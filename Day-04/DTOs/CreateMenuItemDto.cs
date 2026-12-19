using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public sealed class CreateMenuItemDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    public decimal Price { get; set; }
}
