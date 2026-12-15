namespace AlincaSoftApi.DTOs;

/// <summary>The logo is optional on update: without a file the current logo stays.</summary>
public class PartnerPutDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public IFormFile? Logo { get; set; }
    public LocalizedText LogoAlt { get; set; } = new();
}
