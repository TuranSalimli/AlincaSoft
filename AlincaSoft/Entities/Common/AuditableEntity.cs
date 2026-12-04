namespace AlincaSoftApi.Entities;

/// <summary>Audit fields are filled by <c>AuditableEntitySaveChangesInterceptor</c>.</summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }

    public DateTime? LastModifiedAt { get; set; }
    public string? LastModifiedBy { get; set; }

    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }
}
