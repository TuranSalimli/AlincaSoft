using System.ComponentModel.DataAnnotations;

namespace AlincaSoftApi.DTOs.Auth;

public class RegisterDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string UserName { get; set; } = null!;

    [Required, StringLength(200)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = null!;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = null!;
}
