using AddisEats.Api.DTOs;
using AddisEats.Api.Interfaces;
using AddisEats.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu")]
[Produces("application/json")]
public sealed class MenuController(
    IMenuService menuService,
    IOptions<MenuOptions> menuOptions) : ControllerBase
{
    /// <summary>Gets menu items, optionally filtered by category.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MenuItemDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<MenuItemDto>> GetAll([FromQuery] string? category)
    {
        var items = menuService.GetAll(category, menuOptions.Value.DefaultPageSize);
        return Ok(items);
    }

    /// <summary>Gets a menu item by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<MenuItemDto> GetById(int id)
    {
        var item = menuService.GetById(id);
        if (item is null)
            return NotFound(new { message = $"Menu item with id {id} was not found." });

        return Ok(item);
    }

    /// <summary>Creates a menu item.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<MenuItemDto> Create([FromBody] CreateMenuItemDto request)
    {
        if (request.Price <= 0)
            return BadRequest(new { message = "Price must be greater than zero ETB." });

        var created = menuService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
