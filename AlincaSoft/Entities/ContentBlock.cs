using AlincaSoftApi.Enums;

namespace AlincaSoftApi.Entities;

/// <summary>Repeating text blocks of the landing page (about paragraphs, values, process steps, mission arms).</summary>
public class ContentBlock : SortableEntity
{
    public ContentSection Section { get; set; }
    public string? Icon { get; set; }
    public LocalizedText Title { get; set; } = new();
    public LocalizedText Subtitle { get; set; } = new();
    public LocalizedText Text { get; set; } = new();
}
