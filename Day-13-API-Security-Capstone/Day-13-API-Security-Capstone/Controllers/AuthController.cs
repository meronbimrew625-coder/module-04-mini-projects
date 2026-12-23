using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Day13.Contracts;

namespace Day13.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    // Deliberately a security-test stub. Replace with verified user lookup + password hash check.
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult Login([FromBody] LoginRequest request) =>
        Problem(statusCode: StatusCodes.Status501NotImplemented,
            title: "Connect this endpoint to the application's credential store.");
}
