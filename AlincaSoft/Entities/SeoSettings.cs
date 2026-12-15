namespace AlincaSoftApi.Entities;

/// <summary>Site-wide SEO (a single row). Page meta falls back to these values.</summary>
public class SeoSettings : AuditableEntity
{
    public string SiteName { get; set; } = string.Empty;

    /// <summary>The one main address of the site (https://example.com): canonical links and the sitemap use it.</summary>
    public string SiteUrl { get; set; } = string.Empty;

    public string? LogoUrl { get; set; }
    public string? OgImageUrl { get; set; }
    public string? FaviconUrl { get; set; }
    public LocalizedText DefaultTitle { get; set; } = new();
    public LocalizedText DefaultDescription { get; set; } = new();
    public LocalizedText OgImageAlt { get; set; } = new();
}

/// <summary>Meta title and description of one fixed page (home, about, contact, lists).</summary>
public class PageSeo : AuditableEntity
{
    public PageKey Page { get; set; }
    public LocalizedText MetaTitle { get; set; } = new();
    public LocalizedText MetaDescription { get; set; } = new();
}
