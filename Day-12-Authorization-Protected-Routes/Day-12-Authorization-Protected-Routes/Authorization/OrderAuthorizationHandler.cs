using System.Security.Claims;
using Day12Authorization.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Day12Authorization.Authorization;

public sealed class OrderAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order order)
    {
        var subject = context.User.FindFirstValue("sub");
        if (!Guid.TryParse(subject, out var userId))
            return Task.CompletedTask;

        var role = context.User.FindFirstValue("role");

        if (role == "Admin")
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        switch (requirement.Name)
        {
            case "ReadOrder":
                if (role == "Customer" && order.CustomerId == userId)
                    context.Succeed(requirement);
                else if (role == "RestaurantOwner" &&
                         Guid.TryParse(context.User.FindFirstValue("restaurant_id"), out var restaurantId) &&
                         order.RestaurantId == restaurantId)
                    context.Succeed(requirement);
                else if (role == "Courier" && order.CourierId == userId)
                    context.Succeed(requirement);
                break;

            case "CancelOrder":
                if (role == "Customer" && order.CustomerId == userId && order.Status == "Placed")
                    context.Succeed(requirement);
                break;

            case "UpdateOrderStatus":
                if (role == "RestaurantOwner" &&
                    Guid.TryParse(context.User.FindFirstValue("restaurant_id"), out var ownerRestaurantId) &&
                    order.RestaurantId == ownerRestaurantId)
                    context.Succeed(requirement);
                else if (role == "Courier" && order.CourierId == userId)
                    context.Succeed(requirement);
                break;
        }

        return Task.CompletedTask;
    }
}
