using AddisEats.Api.AI;
using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Common;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Orders")]
[Route("api/v1/orders")]
[Produces("application/json")]
[Authorize]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[EnableRateLimiting("orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly IAuthorizationService _authorization;
    private readonly IComplaintEventQueue _complaintEvents;

    public OrdersController(
        IOrderService orders,
        IAuthorizationService authorization,
        IComplaintEventQueue complaintEvents)
    {
        _orders = orders;
        _authorization = authorization;
        _complaintEvents = complaintEvents;
    }

    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOne(int id)
    {
        var result = _orders.GetById(id);
        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        var order = result.Value!;
        var allowed = await _authorization.AuthorizeAsync(
            User, order, OrderOperations.Read);

        if (!allowed.Succeeded)
            return Forbid();

        return Ok(order.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var customerId))
            return Forbid();

        var phone = User.FindFirst("phone")?.Value;
        if (string.IsNullOrWhiteSpace(phone))
            return Forbid();

        var result = _orders.Place(request, customerId, phone);
        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        var order = result.Value!;
        return CreatedAtAction(
            nameof(GetOne), new { id = order.Id }, order.ToDto());
    }

    [HttpPatch("{id:int:min(1)}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateStatus(
        int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var orderResult = _orders.GetById(id);
        if (!orderResult.IsSuccess)
            return ApiProblems.Result(HttpContext, orderResult.Error!);

        var allowed = await _authorization.AuthorizeAsync(
            User, orderResult.Value!, OrderOperations.UpdateStatus);

        if (!allowed.Succeeded)
            return Forbid();

        if (!Enum.TryParse<OrderStatus>(
            request.Status, ignoreCase: false, out var status))
        {
            return ApiProblems.Result(
                HttpContext, 400, "VALIDATION_FAILED",
                "Invalid order status", "Choose a supported order status.");
        }

        var result = _orders.UpdateStatus(id, status);
        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return NoContent();
    }

    [HttpPost("{id:int:min(1)}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id)
    {
        var orderResult = _orders.GetById(id);
        if (!orderResult.IsSuccess)
            return ApiProblems.Result(HttpContext, orderResult.Error!);

        var allowed = await _authorization.AuthorizeAsync(
            User, orderResult.Value!, OrderOperations.Cancel);

        if (!allowed.Succeeded)
            return Forbid();

        var result = _orders.UpdateStatus(id, OrderStatus.Cancelled);
        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return NoContent();
    }

    [HttpGet("{id:int:min(1)}/payment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentDetails(int id)
    {
        var orderResult = _orders.GetById(id);
        if (!orderResult.IsSuccess)
            return ApiProblems.Result(HttpContext, orderResult.Error!);

        var allowed = await _authorization.AuthorizeAsync(
            User, orderResult.Value!, OrderOperations.ViewPaymentDetails);

        if (!allowed.Succeeded)
            return Forbid();

        var order = orderResult.Value!;

        // Demo response only: no payment provider is integrated yet.
        return Ok(new
        {
            orderId = order.Id,
            totalEtb = order.TotalEtb,
            paymentIntegration = "NotIntegrated"
        });
    }

    [HttpPost("{id:int:min(1)}/complaints")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateComplaint(int id, [FromBody] CreateComplaintRequest request)
    {
        var orderResult = _orders.GetById(id);
        if (!orderResult.IsSuccess)
            return ApiProblems.Result(HttpContext, orderResult.Error!);

        var order = orderResult.Value!;
        var allowed = await _authorization.AuthorizeAsync(User, order, OrderOperations.CreateComplaint);
        if (!allowed.Succeeded)
            return Forbid();

        if (!int.TryParse(User.FindFirst("sub")?.Value, out var customerId) || customerId <= 0)
            return Forbid();

        var complaint = ComplaintStore.Add(order.Id, customerId, request.Text.Trim());
        _complaintEvents.Publish(new ComplaintRaised(complaint.Id));

        return StatusCode(StatusCodes.Status201Created, new
        {
            complaint.Id,
            complaint.OrderId,
            complaint.Category,
            complaint.ProcessingStatus,
            complaint.SupportQueue,
            complaint.CreatedAtUtc,
            message = "Your complaint has been received."
        });
    }
}

