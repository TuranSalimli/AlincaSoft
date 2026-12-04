using System.ComponentModel.DataAnnotations;

namespace AlincaSoftApi.DTOs.Auth;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}
