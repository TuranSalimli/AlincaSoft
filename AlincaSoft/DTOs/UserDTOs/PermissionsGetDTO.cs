namespace AlincaSoftApi.DTOs;

public class PermissionsGetDTO
{
    public List<string> Permissions { get; set; } = [];
    public List<RoleGetDTO> Roles { get; set; } = [];
}

public class RoleGetDTO
{
    public Roles Role { get; set; }
    public List<string> DefaultPermissions { get; set; } = [];
    public bool CanCustomize { get; set; }
}
