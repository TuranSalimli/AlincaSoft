namespace AlincaSoftApi.DTOs;

public class TechGroupPostDTO
{
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string Slug { get; set; } = string.Empty;
    public LocalizedText Label { get; set; } = new();
    public List<string> Items { get; set; } = [];
}
