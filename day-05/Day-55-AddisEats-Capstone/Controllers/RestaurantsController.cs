using AddisEats.Api.DTOs;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
[Produces("application/json")]
public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
{
    /// <summary>Returns a paginated restaurant list, optionally filtered by area.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<RestaurantDto>), StatusCodes.Status200OK)]
    public ActionResult<PagedResultDto<RestaurantDto>> GetAll(
        [FromQuery] string? area,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 5)
    {
        if (page < 1 || limit < 1 || limit > 50)
        {
            return BadRequest(new { message = "page must be at least 1 and limit must be between 1 and 50." });
        }

        return Ok(restaurantService.GetRestaurants(area, page, limit));
    }

    /// <summary>Returns one restaurant by its identifier.</summary>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetById(int id)
    {
        var restaurant = restaurantService.GetRestaurantById(id);
        return restaurant is null
            ? NotFound(new { message = $"Restaurant with id {id} was not found." })
            : Ok(restaurant);
    }

    /// <summary>Returns the menu for one restaurant.</summary>
    [HttpGet("{id:int:min(1)}/menu")]
    [ProducesResponseType(typeof(IReadOnlyList<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<MenuItemDto>> GetMenu(int id)
    {
        var result = restaurantService.GetMenu(id);

        if (!result.RestaurantExists)
        {
            return NotFound(new { message = $"Restaurant with id {id} was not found." });
        }

        if (result.Items.Count == 0)
        {
            return NotFound(new { message = $"Restaurant with id {id} has no menu items." });
        }

        return Ok(result.Items);
    }
}
