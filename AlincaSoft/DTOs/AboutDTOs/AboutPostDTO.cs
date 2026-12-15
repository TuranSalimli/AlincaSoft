namespace AlincaSoftApi.DTOs;

public class AboutPostDTO
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public IFormFile? Image { get; set; }
    public LocalizedText ImageAlt { get; set; } = new();
}
