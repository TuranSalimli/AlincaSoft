namespace AlincaSoftApi.Entities;

public class TechGroup : SortableEntity
{
    public string Slug { get; set; } = string.Empty;
    public LocalizedText Label { get; set; } = new();
    public List<string> Items { get; set; } = [];
}
