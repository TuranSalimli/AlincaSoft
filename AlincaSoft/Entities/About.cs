namespace AlincaSoftApi.Entities;

public class About : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public LocalizedText ImageAlt { get; set; } = new();
}
