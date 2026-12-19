using Day57RestApiDesign.DTOs;
using Day57RestApiDesign.Models;
using Day57RestApiDesign.Queries;

namespace Day57RestApiDesign.Services;

public sealed class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _restaurants =
    [
        new() { Id = 1, Name = "Bole Bistro", Area = "Bole", DeliveryFeeEtb = 45m },
        new() { Id = 2, Name = "Kazanchis Kitchen", Area = "Kazanchis", DeliveryFeeEtb = 35m },
        new() { Id = 3, Name = "Piassa Plate", Area = "Piassa", DeliveryFeeEtb = 25m },
        new() { Id = 4, Name = "Lideta Lunchbox", Area = "Lideta", DeliveryFeeEtb = 30m },
        new() { Id = 5, Name = "Bole Garden", Area = "Bole", DeliveryFeeEtb = 20m },
        new() { Id = 6, Name = "Kazanchis Cafe", Area = "Kazanchis", DeliveryFeeEtb = 50m }
    ];

    public PagedResult<RestaurantDto> GetRestaurants(RestaurantQuery query)
    {
        var page = Math.Max(1, query.Page);
        var limit = Math.Clamp(query.Limit, 1, 50);

        IEnumerable<Restaurant> filtered = _restaurants;

        if (!string.IsNullOrWhiteSpace(query.Area))
            filtered = filtered.Where(r => r.Area.Equals(query.Area.Trim(), StringComparison.OrdinalIgnoreCase));

        if (query.Areas is { Count: > 0 })
        {
            var areas = query.Areas
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (areas.Count > 0)
                filtered = filtered.Where(r => areas.Contains(r.Area));
        }

        if (query.MaxFeeEtb.HasValue)
            filtered = filtered.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);

        var all = filtered.OrderBy(r => r.Id).ToList();
        var items = all.Skip((page - 1) * limit).Take(limit)
            .Select(r => new RestaurantDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb))
            .ToList();

        return new PagedResult<RestaurantDto>(
            items, page, limit, all.Count,
            all.Count == 0 ? 0 : (int)Math.Ceiling(all.Count / (double)limit));
    }

    public RestaurantDto? GetRestaurantById(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        return restaurant is null ? null :
            new RestaurantDto(restaurant.Id, restaurant.Name, restaurant.Area, restaurant.DeliveryFeeEtb);
    }
}
