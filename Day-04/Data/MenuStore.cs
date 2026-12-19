using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

// Shared in-memory store: survives across requests, but resets when the app stops.
public sealed class MenuStore
{
    private readonly object _sync = new();
    private readonly List<MenuItem> _items =
    [
        new() { Id = 1, Name = "Doro Wat", Description = "Traditional Ethiopian chicken stew served with injera.", Category = "Traditional", Price = 450.00m },
        new() { Id = 2, Name = "Cheese Pizza", Description = "Pizza topped with mozzarella and tomato sauce.", Category = "Pizza", Price = 550.00m },
        new() { Id = 3, Name = "Shiro", Description = "Spiced chickpea stew served with injera.", Category = "Traditional", Price = 220.00m },
        new() { Id = 4, Name = "Veggie Burger", Description = "Vegetable patty with fresh lettuce and tomato.", Category = "Burger", Price = 380.00m }
    ];
    private int _nextId = 5;

    public List<MenuItem> GetSnapshot()
    {
        lock (_sync) return _items.Select(Clone).ToList();
    }

    public MenuItem? GetById(int id)
    {
        lock (_sync)
        {
            var found = _items.FirstOrDefault(x => x.Id == id);
            return found is null ? null : Clone(found);
        }
    }

    public MenuItem Add(MenuItem item)
    {
        lock (_sync)
        {
            var created = Clone(item);
            created.Id = _nextId++;
            _items.Add(created);
            return Clone(created);
        }
    }

    private static MenuItem Clone(MenuItem x) => new()
    {
        Id = x.Id, Name = x.Name, Description = x.Description,
        Category = x.Category, Price = x.Price
    };
}
