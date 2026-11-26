using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IUserService _users;

    public AuthController(IAuthService auth, IUserService users)
    {
        _auth = auth;
        _users = users;
    }

    // POST /api/auth/register — публичный; всегда создаёт пользователя с ролью User
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _auth.RegisterAsync(dto, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST /api/auth/login — публичный, с rate limiting (политика "login", лимиты в appsettings)
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto, CancellationToken cancellationToken)
    {
        var result = await _auth.LoginAsync(dto, cancellationToken);

        if (result.Status == LoginStatus.Success)
            return Ok(result.Response);

        if (result.Status == LoginStatus.AccountDisabled)
            return StatusCode(StatusCodes.Status403Forbidden, new { error = "Учётная запись отключена администратором." });

        return Unauthorized(new { error = "Неверный логин или пароль." });
    }

    // GET /api/auth/me — профиль текущего пользователя по токену
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null) return Unauthorized();

        var user = await _users.GetByIdAsync(userId.Value, cancellationToken);
        if (user is null || !user.IsActive) return Unauthorized();

        return Ok(user);
    }
}
