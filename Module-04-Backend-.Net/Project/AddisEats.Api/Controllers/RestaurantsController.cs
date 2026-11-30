using AddisEats.Api.Common;
using AddisEats.Api.Errors;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Models.Queries;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

/// <summary>
/// Searches restaurants and retrieves restaurant menu information.
/// </summary>
[ApiController]
[Tags("Restaurants")]
[Route("api/v1/restaurants")]
[Produces("application/json")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurants;
    private readonly IMenuService _menu;

    public RestaurantsController(
        IRestaurantService restaurants,
        IMenuService menu)
    {
        _restaurants = restaurants;
        _menu = menu;
    }

    /// <summary>
    /// Lists restaurants with optional area, delivery fee, sorting,
    /// and pagination filters.
    /// </summary>
    /// <param name="query">Restaurant search and pagination criteria.</param>
    /// <response code="200">The matching restaurant page.</response>
    /// <response code="400">A query parameter or sort field is invalid.</response>
    /// <response code="422">The maximum delivery fee is invalid.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<PagedResult<RestaurantDto>> GetAll(
        [FromQuery] RestaurantQuery query)
    {
        if (query.MaxFeeEtb < 0)
        {
            return ApiProblems.Result(
                HttpContext, 422, "AMOUNT_INVALID",
                "Invalid delivery fee",
                "Maximum delivery fee cannot be negative.");
        }

        var allowedSorts = new[]
        {
            "name", "-name",
            "deliveryFeeEtb", "-deliveryFeeEtb"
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

        query.Limit = Math.Min(query.Limit, 100);

        var data = _restaurants.Search(query)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(new PagedResult<RestaurantDto>(
            data,
            query.Page,
            query.Limit,
            _restaurants.CountAll(query)));
    }

    /// <summary>Retrieves public information about one restaurant.</summary>
    /// <param name="id">Positive restaurant identifier.</param>
    /// <response code="200">The restaurant was found.</response>
    /// <response code="404">The restaurant does not exist.</response>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var result = _restaurants.GetById(id);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        return Ok(result.Value!.ToDto());
    }

    /// <summary>Retrieves the menu belonging to a restaurant.</summary>
    /// <param name="id">Positive restaurant identifier.</param>
    /// <response code="200">The restaurant menu, possibly an empty list.</response>
    /// <response code="404">The restaurant does not exist.</response>
    [HttpGet("{id:int:min(1)}/menu")]
    [ProducesResponseType(typeof(List<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetMenu(int id)
    {
        var restaurant = _restaurants.GetById(id);

        if (!restaurant.IsSuccess)
            return ApiProblems.Result(HttpContext, restaurant.Error!);

        var items = _menu.GetByRestaurantId(id)
            .Select(item => item.ToDto())
            .ToList();

        return Ok(items);
    }
}

