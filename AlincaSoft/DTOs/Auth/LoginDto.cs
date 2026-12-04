using System.ComponentModel.DataAnnotations;

namespace AlincaSoftApi.DTOs.Auth;

public class LoginDto
{
    [Required]
    public string UserNameOrEmail { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
