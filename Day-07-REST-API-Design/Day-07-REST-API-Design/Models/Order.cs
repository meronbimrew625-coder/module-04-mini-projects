namespace Day07.RestApiDesign.Models;

public enum OrderStatus
{
    Pending,
    Accepted,
    Preparing,
    Delivered,
    Cancelled
}

public sealed record Order(
    int Id,
    int RestaurantId,
    IReadOnlyList<string> Items,
    decimal TotalEtb,
    OrderStatus Status,
    DateTime CreatedAtUtc);
