namespace AlincaSoftApi.DTOs;

public class PartnerGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public LocalizedText LogoAlt { get; set; } = new();
    public string? Website { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}
