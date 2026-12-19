using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

internal static class RestaurantSeedData
{
    public static IReadOnlyList<Restaurant> Create()
    {
        var restaurants = new List<Restaurant>();
        var areas = new[]
        {
            new { Name = "Bole", Places = new[] { "Bole Atlas", "Bole Medhanialem", "Bole Rwanda" } },
            new { Name = "Kazanchis", Places = new[] { "Kazanchis Main Road", "Kazanchis Business District", "Near UNECA" } },
            new { Name = "Piassa", Places = new[] { "Churchill Avenue", "Arada Street", "Near St. George" } },
            new { Name = "Lideta", Places = new[] { "Lideta Main Road", "Lideta Market", "Mexico Square" } }
        };

        var names = new[]
        {
            ("Habesha Table", "Ethiopian", 4.7m),
            ("Bole Bistro", "International", 4.4m),
            ("Green Garden Cafe", "Vegetarian", 4.5m),
            ("Zoma Kitchen", "Ethiopian", 4.6m),
            ("Kazanchis Grill", "Grill", 4.3m),
            ("Blue Nile Cafe", "Cafe", 4.2m),
            ("Piassa Traditional", "Ethiopian", 4.8m),
            ("Arada Pasta House", "Italian", 4.1m),
            ("St. George Bakery", "Bakery", 4.4m),
            ("Lideta Family Kitchen", "Ethiopian", 4.6m),
            ("Mexico Fresh", "Healthy", 4.3m),
            ("Lideta Pizza Corner", "Pizza", 4.2m)
        };

        var menuNames = new[]
        {
            ("Doro Wat", "Traditional chicken stew with injera.", 420m),
            ("Shiro", "Slow-cooked chickpea stew.", 180m),
            ("Tibs", "Sautéed beef with onions and peppers.", 360m),
            ("Misir Wat", "Spiced red lentil stew.", 160m),
            ("Firfir", "Injera pieces tossed in berbere sauce.", 190m),
            ("Vegetable Platter", "A selection of seasonal vegetables.", 230m)
        };

        for (var i = 0; i < names.Length; i++)
        {
            var areaIndex = i / 3;
            var localIndex = i % 3;
            var (name, cuisine, rating) = names[i];

            var menu = menuNames.Select((item, menuIndex) => new MenuItem
            {
                Id = (i * 6) + menuIndex + 1,
                Name = item.Item1,
                Description = item.Item2,
                PriceEtb = item.Item3 + (i % 3 * 10)
            }).ToList();

            restaurants.Add(new Restaurant
            {
                Id = i + 1,
                Name = name,
                Area = areas[areaIndex].Name,
                Address = areas[areaIndex].Places[localIndex] + ", Addis Ababa",
                Cuisine = cuisine,
                Rating = rating,
                MenuItems = menu
            });
        }

        return restaurants;
    }
}
