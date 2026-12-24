using System.Security.Claims;
using Day14FileUploads.Uploads;
using Microsoft.AspNetCore.Authorization;

namespace Day14FileUploads.Authorization;

public sealed class UploadResourceHandler : AuthorizationHandler<UploadResourceRequirement, UploadRecord?>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, UploadResourceRequirement requirement, UploadRecord? resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? context.User.FindFirstValue("sub");
        var role = context.User.FindFirstValue(ClaimTypes.Role) ?? context.User.FindFirstValue("role");

        if (string.IsNullOrWhiteSpace(userId)) return Task.CompletedTask;

        var isRestaurantStaff = role is "RestaurantOwner" or "RestaurantManager";
        var isCourier = role == "Courier";
        var isCustomer = role == "Customer";

        var allowed = requirement.Action switch
        {
            UploadResourceAction.WriteMenuPhoto => isRestaurantStaff,
            UploadResourceAction.ReadMenuPhoto => true, // Public menu image after metadata lookup.
            UploadResourceAction.WriteDeliveryConfirmation => isCourier,
            UploadResourceAction.ReadDeliveryConfirmation =>
                resource is not null && (isCourier && resource.OwnerUserId == userId ||
                                         isCustomer && resource.OwnerUserId == userId ||
                                         isRestaurantStaff && resource.RestaurantId == context.User.FindFirstValue("restaurant_id")),
            _ => false
        };

        if (allowed) context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
