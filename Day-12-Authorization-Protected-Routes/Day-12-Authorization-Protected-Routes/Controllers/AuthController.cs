using Day12Authorization.Contracts;
using Day12Authorization.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day12Authorization.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController(DemoTokenService tokens) : ControllerBase
{
    /// <summary>Issues a short-lived demo JWT for one of the seeded roles.</summary>
    /// <remarks>Demo accounts: CustomerA, CustomerB, RestaurantOwner, Courier, Admin.</remarks>
    /// <response code="200">Demo access token issued.</response>
    /// <response code="400">Unknown account.</response>
    [HttpPost("demo-login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Login(DemoLoginRequest request)
    {
        try { return Ok(new TokenResponse(tokens.Create(request.Account), DateTime.UtcNow.AddMinutes(15))); }
        catch (ArgumentException)
        {
            return BadRequest(new ProblemDetails { Title = "Unknown demo account.", Status = 400 });
        }
    }
}
