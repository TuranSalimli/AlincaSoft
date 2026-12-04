namespace AlincaSoftApi.Entities;

public class ContactInfo : AuditableEntity
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }

    public string? Instagram { get; set; }
    public string? Facebook { get; set; }
    public string? LinkedIn { get; set; }
    public string? YouTube { get; set; }
    public string? GitHub { get; set; }
}
