using AddisEats.Api.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/dev/complaints")]
public sealed class DevelopmentComplaintsController : ControllerBase
{
    private readonly ComplaintClassificationProcessor _processor;
    private readonly IWebHostEnvironment _environment;

    public DevelopmentComplaintsController(
        ComplaintClassificationProcessor processor,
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

        var processed = await _processor.ProcessPendingAsync(
            cancellationToken);

        return Ok(new
        {
            processed,
            message = "Development complaint events processed."
        });
    }
}
