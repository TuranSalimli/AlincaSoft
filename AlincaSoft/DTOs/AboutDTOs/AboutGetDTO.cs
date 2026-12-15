namespace AlincaSoftApi.DTOs;

public class AboutGetDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public LocalizedText ImageAlt { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}
