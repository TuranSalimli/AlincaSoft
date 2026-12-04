namespace AlincaSoftApi.DTOs;

public class MessageGetDTO
{
    public Guid Id { get; set; }
    public MessageType Type { get; set; }
    public MessageStatus Status { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Company { get; set; }
    public List<string> Services { get; set; } = [];
    public string? Budget { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
