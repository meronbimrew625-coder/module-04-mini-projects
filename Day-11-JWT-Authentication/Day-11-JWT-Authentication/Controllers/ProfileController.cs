using System.Security.Claims;
using Day11JwtAuthentication.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day11JwtAuthentication.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
[Produces("application/json")]
public sealed class ProfileController : ControllerBase
{
    /// <summary>Returns the current authenticated user's safe profile.</summary>
    /// <response code="200">Safe profile returned.</response>
    /// <response code="401">A valid bearer access token is required.</response>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        var sub = User.FindFirstValue("sub");
        if (!Guid.TryParse(sub, out var id)) return Unauthorized();
        return Ok(new UserResponse(id, "Not exposed in token", User.FindFirstValue("role") ?? "Customer"));
    }
}
