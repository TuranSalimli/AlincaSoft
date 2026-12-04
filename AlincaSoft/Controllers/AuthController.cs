using AlincaSoftApi.DTOs.Auth;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var error = await authService.RegisterAsync(dto);
        return error is null ? Ok(new { message = "User registered successfully." }) : Conflict(new { message = error });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await authService.LoginAsync(dto);
        return result is null ? Unauthorized(new { message = "Username/email or password is incorrect." }) : Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenDto dto)
    {
        var result = await authService.RefreshAsync(dto.RefreshToken);
        return result is null ? Unauthorized(new { message = "Refresh token is invalid or expired." }) : Ok(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenDto dto)
    {
        await authService.LogoutAsync(dto.RefreshToken);
        return Ok(new { message = "Logged out successfully." });
    }
}
