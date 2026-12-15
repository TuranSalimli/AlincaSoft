namespace AlincaSoftApi.DTOs;

public class ProjectImageAltDTO
{
    public Guid Id { get; set; }
    public LocalizedText ImageAlt { get; set; } = new();
}
