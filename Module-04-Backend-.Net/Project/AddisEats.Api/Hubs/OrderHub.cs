using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

public static class OrderHubEvents
{
    public const string StatusChanged = "OrderStatusChanged";

    public static string GroupName(int orderId) => $"order-{orderId}";
}

public sealed record OrderStatusChangedDto(
    int OrderId,
    string Status
);

[Authorize]
public sealed class OrderHub : Hub
{
    private readonly IOrderService _orders;
    private readonly IAuthorizationService _authorization;

    public OrderHub(
        IOrderService orders,
        IAuthorizationService authorization)
    {
        _orders = orders;
        _authorization = authorization;
    }

    public async Task Watch(int orderId)
    {
        if (orderId <= 0)
            throw new HubException("Invalid order.");

        var result = _orders.GetById(orderId);

        if (!result.IsSuccess || result.Value is null)
            throw new HubException("Order not found.");

        var authorizationResult = await _authorization.AuthorizeAsync(
            Context.User!,
            result.Value,
            OrderOperations.Read);

        if (!authorizationResult.Succeeded)
            throw new HubException("Not permitted.");

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            OrderHubEvents.GroupName(orderId));
    }

    public async Task StopWatching(int orderId)
    {
        if (orderId <= 0)
            return;

        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            OrderHubEvents.GroupName(orderId));
    }
}
