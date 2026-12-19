using Microsoft.AspNetCore.Mvc.Filters;

namespace Day09MiddlewareCapstone.Filters;

public sealed class AuditActionFilter : IAsyncActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var correlationId =
            context.HttpContext.Items["CorrelationId"]?.ToString() ?? "unavailable";

        _logger.LogInformation(
            "AUDIT action starting: {Action} by {User}. CorrelationId: {CorrelationId}",
            context.ActionDescriptor.DisplayName,
            context.HttpContext.User.Identity?.Name ?? "anonymous",
            correlationId);

        var executed = await next();

        _logger.LogInformation(
            "AUDIT action finished: {Action}; Result: {ResultType}; Exception: {HasException}. CorrelationId: {CorrelationId}",
            context.ActionDescriptor.DisplayName,
            executed.Result?.GetType().Name ?? "none",
            executed.Exception is not null,
            correlationId);
    }
}
