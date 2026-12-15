namespace AlincaSoftApi.Entities;

public class ProjectImage : AuditableEntity
{
    public Guid ProjectId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public LocalizedText ImageAlt { get; set; } = new();
    public Project Project { get; set; } = null!;
}
