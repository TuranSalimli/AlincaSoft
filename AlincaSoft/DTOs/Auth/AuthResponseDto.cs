namespace AlincaSoftApi.DTOs.Auth;

public class AuthResponseDto
{
    public string AccessToken { get; init; } = null!;
    public DateTime AccessTokenExpireDate { get; init; }
    public string RefreshToken { get; init; } = null!;
    public DateTime RefreshTokenExpireDate { get; init; }
}
