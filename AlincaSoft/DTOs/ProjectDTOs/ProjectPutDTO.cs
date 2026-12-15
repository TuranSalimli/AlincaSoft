namespace AlincaSoftApi.DTOs;

/// <summary>The main image is optional on update; new gallery images are appended.</summary>
public class ProjectPutDTO
{
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Link { get; set; }
    /// <summary>Blank: generated from the title.</summary>
    public string? Slug { get; set; }
    public LocalizedText MetaTitle { get; set; } = new();
    public LocalizedText MetaDescription { get; set; } = new();
    public LocalizedText ImageAlt { get; set; } = new();
    public IFormFile? Image { get; set; }
    public List<IFormFile>? Images { get; set; }

    /// <summary>Alt texts of the new gallery images, in the same order as <c>Images</c>.</summary>
    public List<LocalizedText>? ImageAlts { get; set; }

    /// <summary>New alt texts of the gallery images that are already uploaded.</summary>
    public List<ProjectImageAltDTO>? ExistingImageAlts { get; set; }
}
