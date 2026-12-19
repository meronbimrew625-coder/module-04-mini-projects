using Microsoft.AspNetCore.Mvc;

namespace Day08.ValidationErrorHandling.Middleware;

public sealed class ProblemDetailsExceptionMiddleware(
    RequestDelegate next,
    ILogger<ProblemDetailsExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var traceId = context.TraceIdentifier;
            logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);
            if (context.Response.HasStarted) throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            var problem = new ProblemDetails
            {
                Type = "https://httpstatuses.com/500",
                Title = "An unexpected server error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "The server could not complete the request. Provide the traceId when contacting support.",
                Instance = context.Request.Path
            };
            problem.Extensions["code"] = "INTERNAL_ERROR";
            problem.Extensions["traceId"] = traceId;
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
