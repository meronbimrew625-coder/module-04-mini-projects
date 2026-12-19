using Microsoft.AspNetCore.Mvc;

namespace Day07.RestApiDesign.Middleware;

public sealed class ProblemDetailsExceptionMiddleware(RequestDelegate next, ILogger<ProblemDetailsExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled API exception");
            if (context.Response.HasStarted) throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Type = "https://httpstatuses.com/500",
                Title = "An unexpected server error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "The server could not complete the request.",
                Instance = context.Request.Path
            };
            problem.Extensions["code"] = "INTERNAL_ERROR";
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
