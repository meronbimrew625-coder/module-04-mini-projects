using System.Diagnostics;

namespace Day10.LoggingApi.Middleware;

/// <summary>Accepts or generates a correlation ID and returns it on every response.</summary>
public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-ID";
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    // Do not inject scoped services into middleware constructors.
    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var supplied = context.Request.Headers[HeaderName].FirstOrDefault();
        var id = IsSafe(supplied) ? supplied! : ActivityTraceId.CreateRandom().ToString();
        context.TraceIdentifier = id;
        context.Items[HeaderName] = id;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = id;
            return Task.CompletedTask;
        });

        using (_logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = id }))
        {
            _logger.LogInformation("Request started Method={Method} Path={Path} CorrelationId={CorrelationId}",
                context.Request.Method, context.Request.Path, id);
            await _next(context);
        }
    }

    private static bool IsSafe(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 64 &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}
