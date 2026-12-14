using AddisEats.Api.Background;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/dev/concurrency-counter")]
public sealed class DevelopmentConcurrencyController : ControllerBase
{
    private readonly RequestCounter _counter;
    private readonly IWebHostEnvironment _environment;

    public DevelopmentConcurrencyController(
        RequestCounter counter,
        IWebHostEnvironment environment)
    {
        _counter = counter;
        _environment = environment;
    }

    [HttpPost]
    public IActionResult Increment()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        return Ok(new
        {
            count = _counter.Increment()
        });
    }

    [HttpGet]
    public IActionResult GetCount()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        return Ok(new
        {
            count = _counter.Current
        });
    }
}
