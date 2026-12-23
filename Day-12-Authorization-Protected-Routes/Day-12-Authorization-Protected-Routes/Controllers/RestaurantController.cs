using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day12Authorization.Controllers;

[ApiController]
[Route("api/restaurant")]
[Authorize]
public sealed class RestaurantController : ControllerBase
{
    /// <summary>Restaurant management endpoint protected by the RestaurantManager role-and-claim policy.</summary>
    /// <response code="200">Management permission granted.</response>
    /// <response code="401">No valid access token.</response>
    /// <response code="403">Role or permission claim is missing.</response>
    [HttpGet("management")]
    [Authorize(Policy = "RestaurantManager")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public IActionResult Management() => Ok(new { message = "Restaurant management policy satisfied." });
}
