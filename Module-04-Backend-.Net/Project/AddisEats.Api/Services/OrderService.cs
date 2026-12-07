using Microsoft.AspNetCore.SignalR;
using AddisEats.Api.Hubs;
using AddisEats.Api.Common;
using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Notifications;
using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private readonly IRestaurantService _restaurants;
    private readonly IMenuService _menu;
    private readonly ILogger<OrderService> _logger;
    private readonly IOrderEventQueue _events;
    private readonly IHubContext<OrderHub> _hub;

    public OrderService(
        IRestaurantService restaurants,
        IMenuService menu,
        ILogger<OrderService> logger,
        IOrderEventQueue events, IHubContext<OrderHub> hub)
    {
        _restaurants = restaurants;
        _menu = menu;
        _logger = logger;
        _events = events;
        _hub = hub;
    }

    public Result<Order> GetById(int id)
    {
        var order = OrderStore.Orders.FirstOrDefault(o => o.Id == id);

        if (order is null)
        {
            return Result<Order>.Fail(
                "ORDER_NOT_FOUND",
                $"Order {id} was not found.",
                404);
        }

        return Result<Order>.Ok(order);
    }

    public Result<Order> Place(CreateOrderRequest request, int customerId, string authenticatedPhone)
    {
        var restaurantResult = _restaurants.GetById(request.RestaurantId);

        if (!restaurantResult.IsSuccess)
        {
            var error = restaurantResult.Error!;

            _logger.LogInformation(
                "Order rejected because restaurant {RestaurantId} was not found. ErrorCode: {ErrorCode}",
                request.RestaurantId,
                error.Code);

            return Result<Order>.Fail(
                error.Code, error.Message, error.Status);
        }

        var restaurant = restaurantResult.Value!;

        if (!restaurant.IsOpen)
        {
            _logger.LogInformation(
                "Order rejected because restaurant {RestaurantId} is closed.",
                restaurant.Id);

            return Result<Order>.Fail(
                "RESTAURANT_CLOSED",
                "This restaurant is currently closed and cannot accept orders.",
                409);
        }

        var openStatuses = new[]
        {
            OrderStatus.Placed,
            OrderStatus.Preparing,
            OrderStatus.Ready
        };

        var openOrderCount = OrderStore.Orders.Count(order =>
            order.Phone == authenticatedPhone &&
            openStatuses.Contains(order.Status));

        if (openOrderCount >= 5)
        {
            _logger.LogInformation(
                "Order rejected because the open-order limit was reached for restaurant {RestaurantId}.",
                restaurant.Id);

            return Result<Order>.Fail(
                "TOO_MANY_OPEN_ORDERS",
                "This phone number already has five open orders.",
                409);
        }

        var orderLines = new List<OrderLine>();
        decimal subtotal = 0m;

        foreach (var requestedLine in request.Items)
        {
            var menuResult = _menu.GetById(requestedLine.MenuItemId);

            if (!menuResult.IsSuccess)
            {
                var error = menuResult.Error!;

                _logger.LogInformation(
                    "Order rejected because menu item {MenuItemId} was not found.",
                    requestedLine.MenuItemId);

                return Result<Order>.Fail(
                    error.Code, error.Message, error.Status);
            }

            var menuItem = menuResult.Value!;

            if (menuItem.RestaurantId != restaurant.Id)
            {
                _logger.LogInformation(
                    "Order rejected because menu item {MenuItemId} does not belong to restaurant {RestaurantId}.",
                    menuItem.Id,
                    restaurant.Id);

                return Result<Order>.Fail(
                    "MENU_ITEM_NOT_IN_RESTAURANT",
                    $"Menu item {menuItem.Id} does not belong to restaurant {restaurant.Id}.",
                    422);
            }

            EnsureValidServerPrice(menuItem);

            var lineTotal = menuItem.PriceEtb * requestedLine.Qty;
            subtotal += lineTotal;

            orderLines.Add(new OrderLine(
                menuItem.Id,
                menuItem.Name,
                requestedLine.Qty,
                menuItem.PriceEtb,
                lineTotal));
        }

        EnsureValidServerPrice(restaurant);

        var deliveryFee = restaurant.DeliveryFeeEtb;
        var total = subtotal + deliveryFee;

        var order = new Order
        {
            Id = OrderStore.Orders.Count == 0
                ? 1
                : OrderStore.Orders.Max(o => o.Id) + 1,

            RestaurantId = restaurant.Id,
            CustomerId = customerId,
            Area = request.Area,
            Phone = authenticatedPhone,
            Items = orderLines,
            SubtotalEtb = subtotal,
            DeliveryFeeEtb = deliveryFee,
            TotalEtb = total,
            IsScheduled = request.IsScheduled,
            ScheduledFor = request.ScheduledFor,
            Notes = request.Notes,
            Status = OrderStatus.Placed
        };

        OrderStore.Orders.Add(order);

        // Publish a fact only. Notification delivery is handled outside this service.
        _events.Publish(new OrderPlaced(order.Id, DateTime.UtcNow));

        _logger.LogInformation(
            "Order {OrderId} placed for {TotalEtb} ETB in {Area}.",
            order.Id,
            order.TotalEtb,
            order.Area);

        return Result<Order>.Ok(order);
    }

    public Result<Order> UpdateStatus(int id, OrderStatus status)
    {
        var result = GetById(id);

        if (!result.IsSuccess)
        {
            var error = result.Error!;

            return Result<Order>.Fail(
                error.Code, error.Message, error.Status);
        }

        var order = result.Value!;

        if (order.Status == OrderStatus.Delivered
            && status == OrderStatus.Cancelled)
        {
            _logger.LogInformation(
                "Order status update rejected for order {OrderId} because it was already delivered.",
                order.Id);

            return Result<Order>.Fail(
                "ORDER_ALREADY_DELIVERED",
                "A delivered order cannot be cancelled.",
                409);
        }

        order.Status = status;
        _ = BroadcastOrderStatusAsync(order.Id, order.Status.ToString());

        _logger.LogInformation(
            "Order {OrderId} status changed to {OrderStatus}.",
            order.Id,
            order.Status);

        return Result<Order>.Ok(order);
    }

    private static void EnsureValidServerPrice(object model)
    {
        var errors = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            errors,
            validateAllProperties: true);

        if (!valid)
        {
            throw new InvalidOperationException(
                "Server-owned pricing data failed validation.");
        }
    }

    private async Task BroadcastOrderStatusAsync(int orderId, string status)
    {
        try
        {
            await _hub.Clients
                .Group(OrderHubEvents.GroupName(orderId))
                .SendAsync(
                    OrderHubEvents.StatusChanged,
                    new OrderStatusChangedDto(orderId, status));
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Could not broadcast status update for order {OrderId}.",
                orderId);
        }
    }
}
