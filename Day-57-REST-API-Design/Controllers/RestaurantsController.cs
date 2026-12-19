using Day57RestApiDesign.Queries;
using Day57RestApiDesign.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day57RestApiDesign.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
public sealed class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;
    public RestaurantsController(IRestaurantService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetRestaurants([FromQuery] RestaurantQuery query)
    {
        if (query.Page < 1 || query.Limit < 1 || query.Limit > 50 || query.MaxFeeEtb < 0)
            return BadRequest(new { message = "Page must be >= 1, limit must be 1-50, and maxFeeEtb cannot be negative." });
        return Ok(_service.GetRestaurants(query));
    }

    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetRestaurant(int id)
    {
        var restaurant = _service.GetRestaurantById(id);
        return restaurant is null ? NotFound() : Ok(restaurant);
    }
}
