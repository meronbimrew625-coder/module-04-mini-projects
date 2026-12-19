using AddisEats.Api.Models;

namespace AddisEats.Api.DTOs;

public class MenuItemDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal PriceEtb { get; init; }

    public static MenuItemDto FromEntity(MenuItem item) => new()
    {
        Id = item.Id,
        Name = item.Name,
        Description = item.Description,
        PriceEtb = item.PriceEtb
    };
}
