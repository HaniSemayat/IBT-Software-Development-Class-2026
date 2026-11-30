using AddisEats.Api.Common;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

/// <summary>
/// Creates, retrieves, and updates customer orders.
/// </summary>
[ApiController]
[Tags("Orders")]
[Route("api/v1/orders")]
[Produces("application/json")]
[Authorize]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    /// <summary>Retrieves one order by its identifier.</summary>
    /// <param name="id">Positive order identifier.</param>
    /// <response code="200">The requested order was found.</response>
    /// <response code="404">No order exists with that identifier.</response>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var result = _orders.GetById(id);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return Ok(result.Value!.ToDto());
    }

    /// <summary>Creates a new customer order.</summary>
    /// <param name="request">Customer details and requested menu items.</param>
    /// <response code="201">The order was created and its representation is returned.</response>
    /// <response code="400">The request contains invalid fields.</response>
    /// <response code="404">The restaurant or a requested menu item was not found.</response>
    /// <response code="409">The restaurant is closed or the customer has too many open orders.</response>
    /// <response code="422">A requested menu item does not belong to the selected restaurant.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<OrderDto> Create(
        [FromBody] CreateOrderRequest request)
    {
        var result = _orders.Place(request);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        var order = result.Value!;

        return CreatedAtAction(
            nameof(GetOne),
            new { id = order.Id },
            order.ToDto());
    }

    /// <summary>Changes the status of an existing order.</summary>
    /// <param name="id">Positive order identifier.</param>
    /// <param name="request">The requested new order status.</param>
    /// <response code="204">The order status was updated successfully.</response>
    /// <response code="400">The requested status is invalid.</response>
    /// <response code="404">The order does not exist.</response>
    /// <response code="409">The requested change conflicts with the current order state.</response>
    [HttpPatch("{id:int:min(1)}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult UpdateStatus(
        int id,
        [FromBody] UpdateOrderStatusRequest request)
    {
        if (!Enum.TryParse<OrderStatus>(
                request.Status,
                ignoreCase: false,
                out var status))
        {
            return ApiProblems.Result(
                HttpContext,
                400,
                "VALIDATION_FAILED",
                "Invalid order status",
                "Choose a supported order status.");
        }

        var result = _orders.UpdateStatus(id, status);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return NoContent();
    }
}


