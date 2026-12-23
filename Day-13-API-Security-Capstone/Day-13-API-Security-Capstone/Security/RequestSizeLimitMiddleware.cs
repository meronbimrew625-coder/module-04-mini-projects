namespace Day13.Security;

// Complements Kestrel's transport-level 64 KB limit for hosting setups that buffer requests.
public sealed class RequestSizeLimitMiddleware(RequestDelegate next)
{
    private const long MaximumBytes = 64 * 1024;

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.ContentLength is > MaximumBytes)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Request body too large.",
                status = 413,
                traceId = context.TraceIdentifier
            });
            return;
        }
        await next(context);
    }
}
