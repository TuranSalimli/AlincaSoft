namespace AlincaSoftApi.DTOs;

public class PageSeoPutDTO
{
    public LocalizedText MetaTitle { get; set; } = new();
    public LocalizedText MetaDescription { get; set; } = new();
}

public class PageSeoGetDTO : PageSeoPutDTO
{
    public PageKey Page { get; set; }
}

public class SeoSettingsPutDTO
{
    public string SiteName { get; set; } = string.Empty;
    public string SiteUrl { get; set; } = string.Empty;
    public LocalizedText DefaultTitle { get; set; } = new();
    public LocalizedText DefaultDescription { get; set; } = new();
    public LocalizedText OgImageAlt { get; set; } = new();

    /// <summary>Shown when a link of the site is shared. Recommended 1200x630.</summary>
    public IFormFile? OgImage { get; set; }
    public IFormFile? Favicon { get; set; }
    public IFormFile? Logo { get; set; }
    public bool RemoveOgImage { get; set; }
    public bool RemoveFavicon { get; set; }
    public bool RemoveLogo { get; set; }
}

public class SeoSettingsGetDTO
{
    public Guid Id { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string SiteUrl { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? OgImageUrl { get; set; }
    public string? FaviconUrl { get; set; }
    public LocalizedText DefaultTitle { get; set; } = new();
    public LocalizedText DefaultDescription { get; set; } = new();
    public LocalizedText OgImageAlt { get; set; } = new();
    public List<PageSeoGetDTO> Pages { get; set; } = [];
}

public record SiteAlternateDTO(string Lang, string Url);

/// <summary>Everything the head of one page needs, in one language. Found=false: the page does not exist (404).</summary>
public record SiteMetaDTO(
    bool Found,
    string Lang,
    string Path,
    string Title,
    string Description,
    string Canonical,
    string? Image,
    string? ImageAlt,
    string? Favicon,
    string Locale,
    string SiteName,
    bool NoIndex,
    List<SiteAlternateDTO> Alternates,
    List<Dictionary<string, object?>> JsonLd);
