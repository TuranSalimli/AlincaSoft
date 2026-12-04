namespace AlincaSoftApi.Entities;

public class ProjectImage : AuditableEntity
{
    public Guid ProjectId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public Project Project { get; set; } = null!;
}
