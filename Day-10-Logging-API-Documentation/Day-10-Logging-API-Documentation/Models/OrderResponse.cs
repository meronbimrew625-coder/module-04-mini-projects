namespace Day10.LoggingApi.Models;

/// <summary>Public representation of an order.</summary>
public sealed record OrderResponse(
    Guid Id,
    string CustomerName,
    string RestaurantName,
    string DeliveryArea,
    decimal SubtotalEtb,
    string Status,
    DateTimeOffset CreatedAtUtc);
