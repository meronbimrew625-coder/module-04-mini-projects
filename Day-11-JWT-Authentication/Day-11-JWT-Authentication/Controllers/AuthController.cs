using Day11JwtAuthentication.Contracts;
using Day11JwtAuthentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day11JwtAuthentication.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    /// <summary>Registers a customer account and issues tokens.</summary>
    /// <response code="201">Account created.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="409">Email already registered.</response>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Register(RegisterRequest request)
    {
        var result = auth.Register(request);
        if (!result.Success) return Conflict(new ProblemDetails { Title = "Registration failed", Detail = result.Error, Status = 409 });
        return StatusCode(201, result.Response);
    }

    /// <summary>Authenticates a user and issues access and refresh tokens.</summary>
    /// <response code="200">Tokens issued.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Invalid credentials.</response>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Login(LoginRequest request)
    {
        var result = auth.Login(request);
        if (!result.Success) return Unauthorized(new ProblemDetails { Title = "Authentication failed", Detail = result.Error, Status = 401 });
        return Ok(result.Response);
    }

    /// <summary>Rotates a refresh token and issues a new token pair.</summary>
    /// <response code="200">Tokens rotated.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Refresh token invalid, expired, or already used.</response>
    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Refresh(RefreshRequest request)
    {
        var result = auth.Refresh(request.RefreshToken);
        if (!result.Success) return Unauthorized(new ProblemDetails { Title = "Refresh failed", Detail = result.Error, Status = 401 });
        return Ok(result.Response);
    }

    /// <summary>Revokes the supplied refresh token.</summary>
    /// <response code="204">Logged out.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Refresh token invalid or already revoked.</response>
    [AllowAnonymous]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Logout(LogoutRequest request)
    {
        if (!auth.Logout(request.RefreshToken))
            return Unauthorized(new ProblemDetails { Title = "Logout failed", Detail = "Refresh token is invalid or already revoked.", Status = 401 });
        return NoContent();
    }
}
