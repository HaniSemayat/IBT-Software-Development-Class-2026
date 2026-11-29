
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

var mode = Environment.GetEnvironmentVariable("DEMO_MODE") ?? "scope-good";

var builder = WebApplication.CreateBuilder();

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.Services.AddScoped<RequestStamp>();

if (mode.StartsWith("auth-", StringComparison.OrdinalIgnoreCase))
{
    builder.Services
        .AddAuthentication("HeaderDemo")
        .AddScheme<AuthenticationSchemeOptions, HeaderDemoAuthHandler>(
            "HeaderDemo", _ => { });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("DemoPolicy", policy =>
            policy.RequireAuthenticatedUser());
    });
}

var app = builder.Build();

switch (mode)
{
    case "scope-bad":
        app.UseMiddleware<BadScopedMiddleware>();
        app.Run(async context =>
        {
            await context.Response.WriteAsync("Bad middleware ran.");
        });
        break;

    case "scope-good":
        app.UseMiddleware<GoodScopedMiddleware>();
        app.Run(async context =>
        {
            await context.Response.WriteAsync("Good middleware ran.");
        });
        break;

    case "auth-good":
    case "auth-bad":
        app.UseRouting();

        if (mode == "auth-good")
            app.UseAuthentication();

        // Inspect the user before authorization executes.
        app.Use(async (context, next) =>
        {
            var authenticated =
                context.User.Identity?.IsAuthenticated == true;

            context.Response.Headers[
                "X-Authenticated-Before-Authorization"
            ] = authenticated.ToString();

            await next();
        });

        if (mode == "auth-bad")
            app.UseAuthentication();

        app.UseAuthorization();

        app.MapGet("/protected", (HttpContext context) =>
            Results.Ok(new
            {
                message = "Protected endpoint reached.",
                user = context.User.Identity?.Name
            }))
            .RequireAuthorization("DemoPolicy");

        break;

    default:
        Console.WriteLine("Unknown experiment mode.");
        return;
}

await app.RunAsync();

public sealed class RequestStamp
{
    public Guid Id { get; } = Guid.NewGuid();
}

// Incorrect: scoped dependency injected into middleware constructor.
public sealed class BadScopedMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RequestStamp _stamp;

    public BadScopedMiddleware(
        RequestDelegate next,
        RequestStamp stamp)
    {
        _next = next;
        _stamp = stamp;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Request-Stamp"] =
            _stamp.Id.ToString();

        await _next(context);
    }
}

// Correct: scoped dependency injected into InvokeAsync.
public sealed class GoodScopedMiddleware
{
    private readonly RequestDelegate _next;

    public GoodScopedMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        RequestStamp stamp)
    {
        context.Response.Headers["X-Request-Stamp"] =
            stamp.Id.ToString();

        await _next(context);
    }
}

// Simple demo authentication using an HTTP header.
public sealed class HeaderDemoAuthHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public HeaderDemoAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult>
        HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(
                "X-Demo-User", out var user)
            || string.IsNullOrWhiteSpace(user))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.ToString())
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}




