namespace AlincaSoftApi.DTOs;

public class ProjectImageGetDTO
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public LocalizedText ImageAlt { get; set; } = new();
}
