using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization.Operations;

public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read =
        new() { Name = nameof(Read) };

    public static readonly OperationAuthorizationRequirement Cancel =
        new() { Name = nameof(Cancel) };

    public static readonly OperationAuthorizationRequirement UpdateStatus =
        new() { Name = nameof(UpdateStatus) };

    public static readonly OperationAuthorizationRequirement ViewPaymentDetails =
        new() { Name = nameof(ViewPaymentDetails) };

    public static readonly OperationAuthorizationRequirement CreateComplaint =
        new() { Name = nameof(CreateComplaint) };
}
