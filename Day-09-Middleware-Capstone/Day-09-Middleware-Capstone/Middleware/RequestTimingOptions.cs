namespace Day09MiddlewareCapstone.Middleware;

public sealed class RequestTimingOptions
{
    public int WarningThresholdMs { get; set; } = 500;
}
