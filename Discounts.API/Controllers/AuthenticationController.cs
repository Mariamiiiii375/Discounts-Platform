using Discounts.Application.Authentication;
using Discounts.Application.Authentication.DTOs;
using Discounts.Domain.Common.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ICurrentUserContext _currentUserContext;

    public AuthenticationController(
        IAuthenticationService authenticationService,
        ICurrentUserContext currentUserContext)
    {
        _authenticationService = authenticationService;
        _currentUserContext = currentUserContext;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        var tokens = await _authenticationService.LoginAsync(dto, cancellationToken);
        if (tokens == null)
            return Unauthorized(new { message = "Invalid email or password, or account is blocked." });

        return Ok(tokens);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _authenticationService.RegisterAsync(dto, cancellationToken);
        if (result == null)
            return BadRequest(new { message = "Registration failed. Email may already be in use or password does not meet requirements." });

        return Ok(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken = default)
    {
        await _authenticationService.LogoutAsync(cancellationToken);
        return Ok(new { message = "Logged out successfully." });
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var userId = _currentUserContext.UserId;
        var role = _currentUserContext.UserRole;

        if (userId == null)
            return Unauthorized();

        return Ok(new
        {
            userId,
            role
        });
    }
}
