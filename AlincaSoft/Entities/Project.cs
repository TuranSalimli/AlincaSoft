namespace AlincaSoftApi.Entities;

public class Project : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public LocalizedText MetaTitle { get; set; } = new();
    public LocalizedText MetaDescription { get; set; } = new();
    public LocalizedText ImageAlt { get; set; } = new();
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public ICollection<ProjectImage> ProjectImages { get; set; } = new List<ProjectImage>();
    public Category Category { get; set; } = null!;
}
