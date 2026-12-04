namespace AlincaSoftApi.Entities;

public class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
