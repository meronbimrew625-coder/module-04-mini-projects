namespace Day10.LoggingApi.Models;

/// <summary>Safe error response returned by the API.</summary>
public sealed record ApiErrorResponse(string Code, string Message, string CorrelationId);
