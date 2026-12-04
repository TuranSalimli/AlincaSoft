namespace AlincaSoftApi.Entities;

/// <summary>Site content that an admin can order and hide.</summary>
public abstract class SortableEntity : AuditableEntity
{
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
