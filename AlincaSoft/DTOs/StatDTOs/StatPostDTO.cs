namespace AlincaSoftApi.DTOs;

public class StatPostDTO
{
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public int Value { get; set; }
    public string Suffix { get; set; } = string.Empty;
    public LocalizedText Label { get; set; } = new();
}
