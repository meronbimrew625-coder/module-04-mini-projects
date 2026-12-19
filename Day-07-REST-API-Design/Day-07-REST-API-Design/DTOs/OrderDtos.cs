using Day07.RestApiDesign.Models;

namespace Day07.RestApiDesign.DTOs;

public sealed record CreateOrderRequest(
    int RestaurantId,
    List<string>? Items,
    decimal TotalEtb);

public sealed record UpdateOrderStatusRequest(OrderStatus Status);

public sealed record OrderDto(
    int Id,
    int RestaurantId,
    IReadOnlyList<string> Items,
    decimal TotalEtb,
    OrderStatus Status,
    DateTime CreatedAtUtc);

public sealed record OrderQuery
{
    public int Page { get; init; } = 1;
    public int Limit { get; init; } = 10;
}

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int Limit,
    int TotalItems,
    int TotalPages);
