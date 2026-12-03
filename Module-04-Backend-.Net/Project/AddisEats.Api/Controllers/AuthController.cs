using AddisEats.Api.Models.Dtos.Auth;
using AddisEats.Api.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

/// <summary>Registers users and manages access and refresh tokens.</summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
[EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    /// <summary>Registers a new customer account.</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<UserResponse> Register(RegisterRequest request)
    {
        var user = _auth.Register(
            request.FullName,
            request.PhoneNumber,
            request.Password);

        if (user is null)
        {
            return Conflict(new
            {
                message = "An account with this phone number already exists."
            });
        }

        var response = new UserResponse(
            user.Id,
            user.FullName,
            user.PhoneNumber,
            user.Role);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Authenticates a user and returns an access and refresh token.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> Login(LoginRequest request)
    {
        var tokens = _auth.Login(request.PhoneNumber, request.Password);

        if (tokens is null)
            return Unauthorized(new { message = "Invalid phone or password" });

        return Ok(tokens);
    }

    /// <summary>Rotates a refresh token and returns a new token pair.</summary>
    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> Refresh(RefreshRequest request)
    {
        var tokens = _auth.Refresh(request.RefreshToken);

        if (tokens is null)
            return Unauthorized(new { message = "Invalid or expired refresh token." });

        return Ok(tokens);
    }

    /// <summary>Revokes the supplied refresh token.</summary>
    [AllowAnonymous]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Logout(LogoutRequest request)
    {
        _auth.Logout(request.RefreshToken);
        return NoContent();
    }
}

