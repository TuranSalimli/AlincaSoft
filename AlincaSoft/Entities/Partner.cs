namespace AlincaSoftApi.Entities;

public class Partner : SortableEntity
{
    public string Name { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public LocalizedText LogoAlt { get; set; } = new();
    public string? Website { get; set; }
}
