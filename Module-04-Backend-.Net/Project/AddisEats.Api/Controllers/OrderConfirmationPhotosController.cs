using AddisEats.Api.Authorization.Operations;
using AddisEats.Api.Data;
using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using AddisEats.Api.Services.Uploads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/orders/{id:int}/confirmation-photo")]
[Produces("application/json")]
public sealed class OrderConfirmationPhotosController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly IAuthorizationService _authorization;
    private readonly IFileStorage _storage;
    private readonly ILogger<OrderConfirmationPhotosController> _logger;

    public OrderConfirmationPhotosController(
        IOrderService orders,
        IAuthorizationService authorization,
        IFileStorage storage,
        ILogger<OrderConfirmationPhotosController> logger)
    {
        _orders = orders;
        _authorization = authorization;
        _storage = storage;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = "Courier")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(UploadLimits.MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimits.MaxRequestBytes)]
    public async Task<IActionResult> Upload(
        int id,
        [FromForm] ImageUploadForm form,
        CancellationToken ct)
    {
        var result = _orders.GetById(id);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        var order = result.Value!;

        if (!int.TryParse(User.FindFirst("sub")?.Value, out var courierId) ||
            order.CourierId != courierId)
            return Forbid();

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
        var oldName = order.ConfirmationPhotoStoredName;

        await using (var input = form.File!.OpenReadStream())
        {
            await _storage.SaveAsync(input, storedName, ct);
        }

        order.ConfirmationPhotoStoredName = storedName;
        order.ConfirmationPhotoOriginalName = image.OriginalName;
        order.ConfirmationPhotoCaption = form.Caption?.Trim();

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
                    "Could not delete replaced confirmation image {StoredName}.",
                    oldName);
            }
        }

        return CreatedAtAction(
            nameof(GetPhoto),
            new { id },
            new
            {
                orderId = id,
                originalName = image.OriginalName,
                caption = form.Caption?.Trim(),
                photoUrl = Url.ActionLink(
                    nameof(GetPhoto), values: new { id })
            });
    }

    [HttpGet]
    public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
    {
        var result = _orders.GetById(id);

        if (!result.IsSuccess)
            return ApiProblems.Result(HttpContext, result.Error!);

        var order = result.Value!;

        var allowed = await _authorization.AuthorizeAsync(
            User, order, OrderOperations.Read);

        if (!allowed.Succeeded)
            return Forbid();

        if (string.IsNullOrWhiteSpace(order.ConfirmationPhotoStoredName))
            return NotFound();

        var stream = await _storage.OpenAsync(
            order.ConfirmationPhotoStoredName, ct);

        if (stream is null)
            return NotFound();

        Response.Headers.CacheControl = "private, no-store";

        var contentType =
            ImageUploadValidator.ContentTypeFromStoredName(
                order.ConfirmationPhotoStoredName);

        return File(stream, contentType);
    }
}
