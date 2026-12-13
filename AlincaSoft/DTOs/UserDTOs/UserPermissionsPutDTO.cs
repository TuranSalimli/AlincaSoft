namespace AlincaSoftApi.DTOs;

public class UserPermissionsPutDTO
{
    /// <summary>Null restores the defaults of the role.</summary>
    public List<string>? Permissions { get; set; }
}
