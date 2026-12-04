namespace AlincaSoftApi.DTOs;

public class ServicePostDTO
{
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string Slug { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public LocalizedText Tag { get; set; } = new();
    public LocalizedText Title { get; set; } = new();
    public LocalizedText Text { get; set; } = new();
    public LocalizedList Points { get; set; } = new();
}
