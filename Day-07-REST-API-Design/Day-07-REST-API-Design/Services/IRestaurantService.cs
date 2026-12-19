using Day07.RestApiDesign.DTOs;
using Day07.RestApiDesign.Models;

namespace Day07.RestApiDesign.Services;

public interface IRestaurantService
{
    IReadOnlyList<Restaurant> GetAll(RestaurantQuery query);
    int Count(RestaurantQuery query);
    Restaurant? GetById(int id);
}
