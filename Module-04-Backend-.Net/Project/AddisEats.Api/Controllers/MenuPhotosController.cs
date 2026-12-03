using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Data;
using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using AddisEats.Api.Services.Uploads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants/{id:int}/menu/{menuItemId:int}/photo")]
[Produces("application/json")]
public sealed class MenuPhotosController : ControllerBase
{
    private readonly IRestaurantService _restaurants;
    private readonly IAuthorizationService _authorization;
    private readonly IFileStorage _storage;
    private readonly ILogger<MenuPhotosController> _logger;

    public MenuPhotosController(
        IRestaurantService restaurants,
        IAuthorizationService authorization,
        IFileStorage storage,
        ILogger<MenuPhotosController> logger)
    {
        _restaurants = restaurants;
        _authorization = authorization;
        _storage = storage;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = "Restaurant")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(UploadLimits.MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimits.MaxRequestBytes)]
    public async Task<IActionResult> Upload(
        int id,
        int menuItemId,
        [FromForm] ImageUploadForm form,
        CancellationToken ct)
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

        var index = MenuStore.Items.FindIndex(
            item => item.Id == menuItemId && item.RestaurantId == id);

        if (index < 0)
        {
            return ApiProblems.Result(
                HttpContext, 404, "MENU_ITEM_NOT_FOUND",
                "Menu item not found",
                "The menu item does not exist in this restaurant.");
        }

        if (form.Caption?.Length > 200)
        {
            return ApiProblems.Result(
                HttpContext, 400, "CAPTION_TOO_LONG",
                "Caption too long",
                "The image caption cannot exceed 200 characters.");
        }

        var validation = await ImageUploadValidator.ValidateAsync(form.File, ct);

        if (validation.ErrorCode is not null)
        {
            return ApiProblems.Result(
                HttpContext, 400,
                validation.ErrorCode,
                "Image upload rejected",
                validation.Message!);
        }

        var image = validation.Image!;
        var storedName = $"{Guid.NewGuid():N}{image.Extension}";
        var oldName = MenuStore.Items[index].PhotoStoredName;

        await using (var input = form.File!.OpenReadStream())
        {
            // Validation reads the signature from its own stream.
            // This fresh stream begins at position zero for storage.
            await _storage.SaveAsync(input, storedName, ct);
        }

        MenuStore.Items[index] = MenuStore.Items[index] with
        {
            PhotoStoredName = storedName,
            PhotoOriginalName = image.OriginalName,
            PhotoCaption = form.Caption?.Trim()
        };

        if (!string.IsNullOrWhiteSpace(oldName))
        {
            try
            {
                await _storage.DeleteAsync(oldName, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Could not delete replaced menu image {StoredName}.",
                    oldName);
            }
        }

        return CreatedAtAction(
            nameof(GetPhoto),
            new { id, menuItemId },
            new
            {
                menuItemId,
                originalName = image.OriginalName,
                caption = form.Caption?.Trim(),
                photoUrl = Url.ActionLink(
                    nameof(GetPhoto), values: new { id, menuItemId })
            });
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPhoto(
        int id, int menuItemId, CancellationToken ct)
    {
        var item = MenuStore.Items.FirstOrDefault(
            x => x.Id == menuItemId && x.RestaurantId == id);

        if (item is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(item.PhotoStoredName))
            return NotFound();

        var stream = await _storage.OpenAsync(item.PhotoStoredName, ct);

        if (stream is null)
            return NotFound();

        Response.Headers.CacheControl = "public, max-age=604800";

        var contentType =
            ImageUploadValidator.ContentTypeFromStoredName(item.PhotoStoredName);

        return File(stream, contentType);
    }
}
