using AddisEats.Api.DTOs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IReadOnlyList<Restaurant> _restaurants = RestaurantSeedData.Create();

    public PagedResultDto<RestaurantDto> GetRestaurants(string? area, int page, int limit)
    {
        IEnumerable<Restaurant> query = _restaurants;

        if (!string.IsNullOrWhiteSpace(area))
        {
            query = query.Where(r => r.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        var totalItems = query.Count();
        var items = query
            .OrderBy(r => r.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(RestaurantDto.FromEntity)
            .ToList();

        return new PagedResultDto<RestaurantDto>
        {
            Items = items,
            Page = page,
            Limit = limit,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)limit)
        };
    }

    public RestaurantDto? GetRestaurantById(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        return restaurant is null ? null : RestaurantDto.FromEntity(restaurant);
    }

    public MenuLookupResult GetMenu(int restaurantId)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null)
        {
            return new MenuLookupResult(false, []);
        }

        var items = restaurant.MenuItems.Select(MenuItemDto.FromEntity).ToList();
        return new MenuLookupResult(true, items);
    }
}
