namespace Day09MiddlewareCapstone.Middleware;

public sealed class ApiKeyMiddleware
{
    private const string HeaderName = "X-API-Key";
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var expectedKey = _configuration["ApiKey"];

        if (string.IsNullOrWhiteSpace(expectedKey)
            || !context.Request.Headers.TryGetValue(HeaderName, out var suppliedKey)
            || !string.Equals(suppliedKey.ToString(), expectedKey, StringComparison.Ordinal))
        {
            _logger.LogWarning(
                "API key rejected for {Path}. Controller execution short-circuited.",
                context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                type = "https://httpstatuses.com/401",
                title = "Unauthorized",
                status = StatusCodes.Status401Unauthorized,
                detail = "A valid X-API-Key header is required.",
                correlationId = context.Items[CorrelationIdMiddleware.ItemKey]?.ToString()
            });
            return; // Critical: do not call _next; the controller will not run.
        }

        await _next(context);
    }
}
