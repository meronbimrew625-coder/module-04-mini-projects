using Day08.ValidationErrorHandling.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Day08.ValidationErrorHandling.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> result, Func<T, IActionResult> onSuccess)
    {
        if (result.IsSuccess && result.Value is not null) return onSuccess(result.Value);
        var (status, title) = result.ErrorCode switch
        {
            "RESTAURANT_NOT_FOUND" or "ORDER_NOT_FOUND" or "PRODUCT_NOT_FOUND" => (404, "Resource not found"),
            "RESTAURANT_NAME_EXISTS" or "ORDER_STATUS_FINAL" => (409, "Business rule conflict"),
            "INVALID_PAGE" or "INVALID_LIMIT" or "AMOUNT_LIMIT_EXCEEDED" => (400, "Invalid request"),
            _ => (400, "Request rejected")
        };
        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{status}",
            Title = title,
            Status = status,
            Detail = result.ErrorMessage,
            Instance = HttpContext.Request.Path
        };
        problem.Extensions["code"] = result.ErrorCode ?? "REQUEST_FAILED";
        problem.Extensions["traceId"] = HttpContext.TraceIdentifier;
        return new ObjectResult(problem) { StatusCode = status, ContentTypes = { "application/problem+json" } };
    }
}
