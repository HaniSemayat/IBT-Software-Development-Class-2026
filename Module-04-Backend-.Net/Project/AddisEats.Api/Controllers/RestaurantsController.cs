using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Common;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Models.Queries;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Restaurants")]
[Route("api/v1/restaurants")]
[Produces("application/json")]
[Authorize]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurants;
    private readonly IMenuService _menu;
    private readonly IAuthorizationService _authorization;

    public RestaurantsController(
        IRestaurantService restaurants,
        IMenuService menu,
        IAuthorizationService authorization)
    {
        _restaurants = restaurants;
        _menu = menu;
        _authorization = authorization;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<PagedResult<RestaurantDto>> GetAll(
        [FromQuery] RestaurantQuery query)
    {
        if (query.MaxFeeEtb < 0)
            return ApiProblems.Result(
                HttpContext, 422, "AMOUNT_INVALID",
                "Invalid delivery fee",
                "Maximum delivery fee cannot be negative.");

        var allowedSorts = new[]
        {
            "name", "-name", "deliveryFeeEtb", "-deliveryFeeEtb"
        };

        if (!string.IsNullOrWhiteSpace(query.Sort)
            && !allowedSorts.Contains(query.Sort.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            return ApiProblems.Result(
                HttpContext, 400, "VALIDATION_FAILED",
                "Unsupported sort field",
                "Sort must be name, -name, deliveryFeeEtb, or -deliveryFeeEtb.");
        }

        query.Limit = Math.Clamp(query.Limit, 1, 100);
        var data = _restaurants.Search(query).Select(r => r.ToDto()).ToList();

        return Ok(new PagedResult<RestaurantDto>(
            data, query.Page, query.Limit, _restaurants.CountAll(query)));
    }

    [HttpGet("{id:int:min(1)}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var result = _restaurants.GetById(id);
        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return Ok(result.Value!.ToDto());
    }

    [HttpGet("{id:int:min(1)}/menu")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetMenu(int id)
    {
        var restaurant = _restaurants.GetById(id);
        if (!restaurant.IsSuccess)
            return ApiProblems.Result(HttpContext, restaurant.Error!);

        return Ok(_menu.GetByRestaurantId(id)
            .Select(item => item.ToDto()).ToList());
    }

    [HttpPost("{id:int:min(1)}/menu")]
    [Authorize(Roles = "Restaurant")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [ProducesResponseType(typeof(MenuItem), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateMenuItem(
        int id, [FromBody] CreateMenuItemRequest request)
    {
        var restaurantResult = _restaurants.GetById(id);
        if (!restaurantResult.IsSuccess)
            return ApiProblems.Result(HttpContext, restaurantResult.Error!);

        var allowed = await _authorization.AuthorizeAsync(
            User,
            restaurantResult.Value!,
            new OperationAuthorizationRequirement { Name = "ManageMenu" });

        if (!allowed.Succeeded)
            return Forbid();

        var result = _menu.Create(
            id, request.Name, request.Description,
            request.PriceEtb, request.Category, request.IsAvailable);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return CreatedAtAction(
            nameof(GetMenu), new { id }, result.Value);
    }

    [HttpPut("{id:int:min(1)}/menu/{menuItemId:int:min(1)}")]
    [Authorize(Roles = "Restaurant")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [ProducesResponseType(typeof(MenuItem), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMenuItem(
        int id, int menuItemId, [FromBody] UpdateMenuItemRequest request)
    {
        var restaurantResult = _restaurants.GetById(id);
        if (!restaurantResult.IsSuccess)
            return ApiProblems.Result(HttpContext, restaurantResult.Error!);

        var allowed = await _authorization.AuthorizeAsync(
            User,
            restaurantResult.Value!,
            new OperationAuthorizationRequirement { Name = "ManageMenu" });

        if (!allowed.Succeeded)
            return Forbid();

        var result = _menu.Update(
            id, menuItemId, request.Name, request.Description,
            request.PriceEtb, request.Category, request.IsAvailable);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return Ok(result.Value);
    }
}


