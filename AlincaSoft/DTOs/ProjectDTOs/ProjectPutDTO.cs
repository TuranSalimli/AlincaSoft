namespace AlincaSoftApi.DTOs;

/// <summary>The main image is optional on update; new gallery images are appended.</summary>
public class ProjectPutDTO
{
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Link { get; set; }
    public IFormFile? Image { get; set; }
    public List<IFormFile>? Images { get; set; }
}
