namespace AlincaSoftApi.DTOs;

public class SignInResponseDTO
{
    public string Name { get; set; } = null!;
    public string AccessToken { get; set; } = null!;
    public DateTime AccessTokenExpireAt { get; set; }
    public string RefreshToken { get; set; } = null!;
    public DateTime RefreshTokenExpireAt { get; set; }
}
