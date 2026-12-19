using Day08.ValidationErrorHandling.DTOs;
using Day08.ValidationErrorHandling.Infrastructure;
using Day08.ValidationErrorHandling.Models;

namespace Day08.ValidationErrorHandling.Services;

public sealed class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _items =
    [
        new(1, "Habesha Kitchen", "Bole", 45m),
        new(2, "Addis Pizza", "Kazanchis", 60m),
        new(3, "Blue Nile Cafe", "Bole", 30m)
    ];
    private int _nextId = 4;

    public Result<IReadOnlyList<Restaurant>> GetAll(int page, int limit)
    {
        if (page < 1) return Result<IReadOnlyList<Restaurant>>.Failure("INVALID_PAGE", "Page must be at least 1.");
        if (limit is < 1 or > 100) return Result<IReadOnlyList<Restaurant>>.Failure("INVALID_LIMIT", "Limit must be between 1 and 100.");
        return Result<IReadOnlyList<Restaurant>>.Success(_items.OrderBy(x => x.Id).Skip((page - 1) * limit).Take(limit).ToList());
    }

    public Result<Restaurant> GetById(int id)
    {
        var found = _items.FirstOrDefault(x => x.Id == id);
        return found is null
            ? Result<Restaurant>.Failure("RESTAURANT_NOT_FOUND", $"Restaurant {id} was not found.")
            : Result<Restaurant>.Success(found);
    }

    public Result<Restaurant> Create(CreateRestaurantRequest request)
    {
        if (_items.Any(x => x.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase)))
            return Result<Restaurant>.Failure("RESTAURANT_NAME_EXISTS", "A restaurant with this name already exists.");
        var created = new Restaurant(_nextId++, request.Name.Trim(), request.Area.Trim(), request.DeliveryFeeEtb);
        _items.Add(created);
        return Result<Restaurant>.Success(created);
    }
}
