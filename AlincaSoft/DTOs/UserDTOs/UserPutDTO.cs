namespace AlincaSoftApi.DTOs;

public class UserPutDTO
{
    public string FullName { get; set; } = string.Empty;
    public Roles Role { get; set; }
    public bool IsActive { get; set; }
}
