using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Day13.Contracts;

namespace Day13.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public sealed class OrdersController : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("ordering")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        // Customer identity comes from the validated token, not the request body.
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(customerId)) return Forbid();

        // Product pricing and payment state must be looked up/created by trusted server-side services.
        return Accepted(new { message = "Validated request. Connect the trusted order service.", traceId = HttpContext.TraceIdentifier });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult List([FromQuery, Range(1, 100)] int page = 1,
                              [FromQuery, Range(1, 50)] int pageSize = 20)
    {
        page = Math.Clamp(page, 1, 10000);
        pageSize = Math.Clamp(pageSize, 1, 50);
        return Ok(new { items = Array.Empty<object>(), page, pageSize, maxPageSize = 50 });
    }
}
