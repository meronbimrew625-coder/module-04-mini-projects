using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace Day09MiddlewareCapstone.Middleware;

public sealed class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;
    private readonly int _warningThresholdMs;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger,
        IOptions<RequestTimingOptions> options)
    {
        _next = next;
        _logger = logger;
        _warningThresholdMs = Math.Max(1, options.Value.WarningThresholdMs);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var correlationId = context.Items[CorrelationIdMiddleware.ItemKey]?.ToString()
                                ?? "unavailable";
            var statusCode = context.Response.StatusCode;

            if (stopwatch.ElapsedMilliseconds >= _warningThresholdMs)
            {
                _logger.LogWarning(
                    "HTTP {Method} {Path} returned {StatusCode} in {DurationMs}ms. CorrelationId: {CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    statusCode,
                    stopwatch.ElapsedMilliseconds,
                    correlationId);
            }
            else
            {
                _logger.LogInformation(
                    "HTTP {Method} {Path} returned {StatusCode} in {DurationMs}ms. CorrelationId: {CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    statusCode,
                    stopwatch.ElapsedMilliseconds,
                    correlationId);
            }
        }
    }
}
