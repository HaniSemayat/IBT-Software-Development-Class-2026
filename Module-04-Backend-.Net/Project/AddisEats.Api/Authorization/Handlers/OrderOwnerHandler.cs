using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization.Handlers;

public sealed class OrderOwnerHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Order order)
    {
        var subject = context.User.FindFirst("sub")?.Value;

        if (!int.TryParse(subject, out var customerId))
            return Task.CompletedTask;

        var customerOwnsOrder = order.CustomerId == customerId;

        var permittedOperation =
            requirement.Name == OrderOperations.Read.Name ||
            requirement.Name == OrderOperations.Cancel.Name ||
            requirement.Name == OrderOperations.ViewPaymentDetails.Name ||
            requirement.Name == OrderOperations.CreateComplaint.Name;

        if (customerOwnsOrder && permittedOperation)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}

