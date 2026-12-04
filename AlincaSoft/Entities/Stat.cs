namespace AlincaSoftApi.Entities;

public class Stat : SortableEntity
{
    public int Value { get; set; }
    public string Suffix { get; set; } = string.Empty;
    public LocalizedText Label { get; set; } = new();
}
