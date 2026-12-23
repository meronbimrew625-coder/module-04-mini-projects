using Microsoft.AspNetCore.Authorization;

namespace Day12Authorization.Authorization;

public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read =
        new() { Name = "ReadOrder" };
    public static readonly OperationAuthorizationRequirement Cancel =
        new() { Name = "CancelOrder" };
    public static readonly OperationAuthorizationRequirement UpdateStatus =
        new() { Name = "UpdateOrderStatus" };
}
