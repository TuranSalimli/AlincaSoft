namespace AlincaSoftApi.Entities;

public class RefreshToken : AuditableEntity
{
    /// <summary>SHA-256 hash of the token; the raw value is never stored.</summary>
    public string Token { get; set; } = null!;
    public Guid UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public User User { get; set; } = null!;
}
