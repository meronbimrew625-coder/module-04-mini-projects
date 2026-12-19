using Microsoft.AspNetCore.Mvc;

namespace Day09MiddlewareCapstone.Controllers;

[ApiController]
[Route("api")]
public sealed class DiagnosticsController : ControllerBase
{
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(ILogger<DiagnosticsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        _logger.LogInformation("Health controller action executed.");
        return Ok(new { status = "healthy" });
    }

    [HttpGet("secure/report")]
    public IActionResult SecureReport()
    {
        _logger.LogInformation("SECURE CONTROLLER ACTION EXECUTED.");
        return Ok(new { message = "You reached the protected report." });
    }

    [HttpGet("fail")]
    public IActionResult Fail()
    {
        throw new InvalidOperationException("Demonstration exception.");
    }

    [HttpGet("slow")]
    public async Task<IActionResult> Slow()
    {
        await Task.Delay(650);
        return Ok(new { message = "Slow endpoint completed." });
    }
}
