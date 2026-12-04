using AlincaSoftApi.Enums;

namespace AlincaSoftApi.Entities;

public class User : BaseEntity
{
    public string UserName { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public Roles Role { get; set; } = Roles.User;
    public bool IsActive { get; set; } = true;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
