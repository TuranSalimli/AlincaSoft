namespace AlincaSoftApi.DTOs;

public class ProjectGetDTO
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public LocalizedText MetaTitle { get; set; } = new();
    public LocalizedText MetaDescription { get; set; } = new();
    public LocalizedText ImageAlt { get; set; } = new();
    public List<ProjectImageGetDTO> Images { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
