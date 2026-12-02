using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Data;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization.Handlers;

public sealed class RestaurantOrderAuthorizationHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order order)
    {
        var phone = context.User.FindFirst("phone")?.Value;

        if (string.IsNullOrWhiteSpace(phone))
            return Task.CompletedTask;

        var ownsRestaurant = RestaurantStore.Restaurants.Any(
            restaurant =>
                restaurant.Id == order.RestaurantId &&
                restaurant.OwnerPhone == phone);

        var permittedOperation =
            requirement.Name == OrderOperations.Read.Name ||
            requirement.Name == OrderOperations.Cancel.Name ||
            requirement.Name == OrderOperations.UpdateStatus.Name ||
            requirement.Name == OrderOperations.ViewPaymentDetails.Name;

        if (ownsRestaurant && permittedOperation)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
