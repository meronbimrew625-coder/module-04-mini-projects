using Day07.RestApiDesign.DTOs;
using Day07.RestApiDesign.Models;

namespace Day07.RestApiDesign.Services;

public sealed class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _restaurants =
    [
        new(1, "Habesha Kitchen", "Bole", 45m, true),
        new(2, "Addis Pizza", "Kazanchis", 60m, true),
        new(3, "Blue Nile Cafe", "Bole", 30m, false),
        new(4, "Lalibela Injera", "Piassa", 25m, true),
        new(5, "Merkato Meals", "Merkato", 20m, true)
    ];

    public IReadOnlyList<Restaurant> GetAll(RestaurantQuery query)
    {
        IEnumerable<Restaurant> result = _restaurants;
        if (!string.IsNullOrWhiteSpace(query.Area))
            result = result.Where(r => r.Area.Equals(query.Area, StringComparison.OrdinalIgnoreCase));
        if (query.Areas is { Count: > 0 })
            result = result.Where(r => query.Areas.Contains(r.Area, StringComparer.OrdinalIgnoreCase));
        if (query.MaxFeeEtb.HasValue)
            result = result.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);

        return result.OrderBy(r => r.Id)
            .Skip((query.Page - 1) * query.Limit)
            .Take(query.Limit)
            .ToList();
    }

    public int Count(RestaurantQuery query)
    {
        IEnumerable<Restaurant> result = _restaurants;
        if (!string.IsNullOrWhiteSpace(query.Area))
            result = result.Where(r => r.Area.Equals(query.Area, StringComparison.OrdinalIgnoreCase));
        if (query.Areas is { Count: > 0 })
            result = result.Where(r => query.Areas.Contains(r.Area, StringComparer.OrdinalIgnoreCase));
        if (query.MaxFeeEtb.HasValue)
            result = result.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);
        return result.Count();
    }

    public Restaurant? GetById(int id) => _restaurants.FirstOrDefault(r => r.Id == id);
}
