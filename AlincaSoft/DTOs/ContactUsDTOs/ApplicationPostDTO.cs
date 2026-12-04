namespace AlincaSoftApi.DTOs;

public class ApplicationPostDTO
{
    public string FullName { get; set; } = string.Empty;
    public string? Company { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public List<string> Services { get; set; } = [];
    public string? Budget { get; set; }
    public string? Message { get; set; }
}
