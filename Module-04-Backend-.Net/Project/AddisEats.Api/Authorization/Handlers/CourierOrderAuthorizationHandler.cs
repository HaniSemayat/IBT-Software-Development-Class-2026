using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization.Handlers;

public sealed class CourierOrderAuthorizationHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order order)
    {
        var subject = context.User.FindFirst("sub")?.Value;

        if (!int.TryParse(subject, out var courierId))
            return Task.CompletedTask;

        var isAssignedCourier = order.CourierId == courierId;

        var permittedOperation =
            requirement.Name == OrderOperations.Read.Name ||
            requirement.Name == OrderOperations.UpdateStatus.Name;

        if (isAssignedCourier && permittedOperation)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
