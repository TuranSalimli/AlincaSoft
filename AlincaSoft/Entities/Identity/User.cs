namespace AlincaSoftApi.Entities;

public class User : AuditableEntity
{
    public string UserName { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public Roles Role { get; set; } = Roles.User;
    public bool IsActive { get; set; } = true;

    /// <summary>Changing this value invalidates every access token issued before.</summary>
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString();

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
