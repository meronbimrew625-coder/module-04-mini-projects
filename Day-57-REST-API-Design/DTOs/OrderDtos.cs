using Day57RestApiDesign.Models;

namespace Day57RestApiDesign.DTOs;

public sealed record CreateOrderRequest(
    int RestaurantId,
    string CustomerName,
    List<string> Items,
    decimal TotalEtb);

public sealed record UpdateOrderStatusRequest(OrderStatus Status);

public sealed record OrderDto(
    int Id,
    int RestaurantId,
    string CustomerName,
    IReadOnlyList<string> Items,
    decimal TotalEtb,
    OrderStatus Status,
    DateTime CreatedAtUtc);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int Limit,
    int TotalCount,
    int TotalPages);
