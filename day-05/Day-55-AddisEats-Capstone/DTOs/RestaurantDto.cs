using AddisEats.Api.Models;

namespace AddisEats.Api.DTOs;

public class RestaurantDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Area { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string Cuisine { get; init; } = string.Empty;
    public decimal Rating { get; init; }
    public int MenuItemCount { get; init; }

    // Explicit mapping keeps the domain entity separate from the API response.
    public static RestaurantDto FromEntity(Restaurant restaurant) => new()
    {
        Id = restaurant.Id,
        Name = restaurant.Name,
        Area = restaurant.Area,
        Address = restaurant.Address,
        Cuisine = restaurant.Cuisine,
        Rating = restaurant.Rating,
        MenuItemCount = restaurant.MenuItems.Count
    };
}
