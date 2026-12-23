using System.ComponentModel.DataAnnotations;

namespace Day12Authorization.Contracts;

public sealed record DemoLoginRequest(
    [property: Required] string Account);

public sealed record UpdateOrderStatusRequest(
    [property: Required, RegularExpression("^(Accepted|Preparing|Ready|PickedUp|Delivered)$")]
    string Status);

public sealed record CancelOrderRequest(
    [property: Required, MaxLength(200)] string Reason);

public sealed record TokenResponse(string AccessToken, DateTime ExpiresAtUtc);
public sealed record OrderResponse(Guid Id, Guid CustomerId, Guid RestaurantId, Guid CourierId, string Status, decimal TotalEtb);
