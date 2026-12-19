using AddisEats.Api.DTOs;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    PagedResultDto<RestaurantDto> GetRestaurants(string? area, int page, int limit);
    RestaurantDto? GetRestaurantById(int id);
    MenuLookupResult GetMenu(int restaurantId);
}

public sealed record MenuLookupResult(bool RestaurantExists, IReadOnlyList<MenuItemDto> Items);
