using AlincaSoftApi.DTOs.Auth;

namespace AlincaSoftApi.Services.Interfaces.Internal;

public interface IAuthService
{
    Task<string?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<AuthResponseDto?> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}
