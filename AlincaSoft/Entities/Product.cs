using AlincaSoftApi.Enums;

namespace AlincaSoftApi.Entities;

public class Product : SortableEntity
{
    public string Slug { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ProductStatus Status { get; set; }
    public string Accent { get; set; } = string.Empty;
    public LocalizedText Tag { get; set; } = new();
    public LocalizedText Text { get; set; } = new();
    public LocalizedList Features { get; set; } = new();
    public LocalizedText MetaTitle { get; set; } = new();
    public LocalizedText MetaDescription { get; set; } = new();
}
