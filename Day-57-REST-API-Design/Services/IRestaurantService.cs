using Day57RestApiDesign.DTOs;
using Day57RestApiDesign.Queries;

namespace Day57RestApiDesign.Services;

public interface IRestaurantService
{
    PagedResult<RestaurantDto> GetRestaurants(RestaurantQuery query);
    RestaurantDto? GetRestaurantById(int id);
}
