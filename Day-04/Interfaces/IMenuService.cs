using AddisEats.Api.DTOs;

namespace AddisEats.Api.Interfaces;

public interface IMenuService
{
    IReadOnlyList<MenuItemDto> GetAll(string? category, int pageSize);
    MenuItemDto? GetById(int id);
    MenuItemDto Create(CreateMenuItemDto request);
}
