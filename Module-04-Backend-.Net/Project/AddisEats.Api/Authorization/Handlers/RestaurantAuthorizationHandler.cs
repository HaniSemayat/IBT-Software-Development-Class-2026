using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization.Handlers;

public sealed class RestaurantAuthorizationHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Restaurant>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Restaurant restaurant)
    {
        var phone = context.User.FindFirst("phone")?.Value;

        if (!string.IsNullOrWhiteSpace(phone)
            && restaurant.OwnerPhone == phone)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}