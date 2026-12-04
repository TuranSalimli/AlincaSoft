namespace AlincaSoftApi.DTOs;

public class ContentBlockPostDTO
{
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public ContentSection Section { get; set; }
    public string? Icon { get; set; }
    public LocalizedText Title { get; set; } = new();
    public LocalizedText Subtitle { get; set; } = new();
    public LocalizedText Text { get; set; } = new();
}
