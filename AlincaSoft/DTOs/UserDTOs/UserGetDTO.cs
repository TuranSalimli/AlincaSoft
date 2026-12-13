namespace AlincaSoftApi.DTOs;

public class UserGetDTO
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Roles Role { get; set; }
    public bool IsActive { get; set; }
    /// <summary>Effective permissions: the admin panel shows only these sections.</summary>
    public List<string> Permissions { get; set; } = [];
    public bool HasCustomPermissions { get; set; }
    public DateTime CreatedAt { get; set; }
}
