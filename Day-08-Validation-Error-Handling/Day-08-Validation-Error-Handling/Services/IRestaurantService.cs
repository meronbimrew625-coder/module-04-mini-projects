using Day08.ValidationErrorHandling.DTOs;
using Day08.ValidationErrorHandling.Infrastructure;
using Day08.ValidationErrorHandling.Models;

namespace Day08.ValidationErrorHandling.Services;
public interface IRestaurantService
{
    Result<IReadOnlyList<Restaurant>> GetAll(int page, int limit);
    Result<Restaurant> GetById(int id);
    Result<Restaurant> Create(CreateRestaurantRequest request);
}
