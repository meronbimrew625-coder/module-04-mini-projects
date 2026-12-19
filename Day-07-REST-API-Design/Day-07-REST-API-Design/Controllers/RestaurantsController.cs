using Day07.RestApiDesign.DTOs;
using Day07.RestApiDesign.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day07.RestApiDesign.Controllers;

[Route("api/v1/restaurants")]
public sealed class RestaurantsController(IRestaurantService service) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    public ActionResult<PagedResult<RestaurantDto>> GetRestaurants([FromQuery] RestaurantQuery query)
    {
        if (query.Page < 1)
            return ProblemResponse(400, "INVALID_PAGE", "Invalid page", "Page must be 1 or greater.");
        if (query.Limit < 1 || query.Limit > 100)
            return ProblemResponse(400, "INVALID_LIMIT", "Invalid limit", "Limit must be between 1 and 100.");
        if (query.MaxFeeEtb < 0)
            return ProblemResponse(400, "INVALID_FILTER", "Invalid filter", "maxFeeEtb cannot be negative.");

        var total = service.Count(query);
        var items = service.GetAll(query).Select(r =>
            new RestaurantDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb, r.IsOpen)).ToList();
        return Ok(new PagedResult<RestaurantDto>(items, query.Page, query.Limit, total,
            (int)Math.Ceiling(total / (double)query.Limit)));
    }

    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetRestaurant(int id)
    {
        var restaurant = service.GetById(id);
        return restaurant is null
            ? ProblemResponse(404, "RESTAURANT_NOT_FOUND", "Restaurant not found", $"Restaurant {id} does not exist.")
            : Ok(new RestaurantDto(restaurant.Id, restaurant.Name, restaurant.Area, restaurant.DeliveryFeeEtb, restaurant.IsOpen));
    }
}
