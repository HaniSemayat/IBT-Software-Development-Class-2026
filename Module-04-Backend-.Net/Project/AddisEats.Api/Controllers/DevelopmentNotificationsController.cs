using AddisEats.Api.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/dev/notifications")]
public sealed class DevelopmentNotificationsController : ControllerBase
{
    private readonly OrderNotificationProcessor _processor;
    private readonly IWebHostEnvironment _environment;

    public DevelopmentNotificationsController(
        OrderNotificationProcessor processor,
        IWebHostEnvironment environment)
    {
        _processor = processor;
        _environment = environment;
    }

    [HttpPost("process")]
    public async Task<IActionResult> Process(
        CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var processed = await _processor.ProcessPendingAsync(cancellationToken);

        return Ok(new
        {
            processed,
            message = "Development notification events processed. No real email or SMS was sent."
        });
    }
}