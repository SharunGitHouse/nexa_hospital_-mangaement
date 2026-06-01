using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AuthResponseDto>.Ok(await _authService.LoginAsync(request, cancellationToken), "Login successful."));
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost("users")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<UserDto>>> RegisterUser([FromBody] RegisterUserDto request, CancellationToken cancellationToken)
    {
        var user = await _authService.RegisterUserAsync(request, cancellationToken);
        return CreatedAtAction(nameof(RegisterUser), new { id = user.Id }, ApiResponse<UserDto>.Ok(user, "User registered successfully."));
    }
}
