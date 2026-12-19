using AddisEats.Api.Data;
using AddisEats.Api.DTOs;
using AddisEats.Api.Interfaces;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public sealed class MenuService(MenuStore store) : IMenuService
{
    public IReadOnlyList<MenuItemDto> GetAll(string? category, int pageSize)
    {
        IEnumerable<MenuItem> query = store.GetSnapshot();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase));

        return query.Take(pageSize).Select(ToDto).ToList();
    }

    public MenuItemDto? GetById(int id)
    {
        var item = store.GetById(id);
        return item is null ? null : ToDto(item);
    }

    public MenuItemDto Create(CreateMenuItemDto request)
    {
        var created = store.Add(new MenuItem
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category.Trim(),
            Price = request.Price
        });
        return ToDto(created);
    }

    private static MenuItemDto ToDto(MenuItem x) => new()
    {
        Id = x.Id, Name = x.Name, Description = x.Description,
        Category = x.Category, Price = x.Price
    };
}
