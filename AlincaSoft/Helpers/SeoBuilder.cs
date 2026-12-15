using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace AlincaSoftApi.Helpers;

/// <summary>Everything the SEO output is made of, loaded once per request (only published content).</summary>
public record SeoSnapshot(
    SeoSettings Settings,
    IReadOnlyList<PageSeo> Pages,
    IReadOnlyList<Service> Services,
    IReadOnlyList<Product> Products,
    IReadOnlyList<Project> Projects,
    ContactInfo? Contact);

/// <summary>Pure functions: meta of a page, sitemap.xml and robots.txt. No database access, so they are easy to test.</summary>
public static partial class SeoBuilder
{
    public static readonly string[] Languages = ["az", "en", "ru"];
    public const string DefaultLanguage = "az";
    private const int DescriptionLength = 160;

    public static string NormalizeLanguage(string? lang)
    {
        var value = lang?.Trim().ToLowerInvariant();
        return Languages.Contains(value) ? value! : DefaultLanguage;
    }

    public static string Locale(string lang) => lang switch { "en" => "en_US", "ru" => "ru_RU", _ => "az_AZ" };

    public static string SiteUrl(SeoSettings settings) => settings.SiteUrl.Trim().TrimEnd('/');

    /// <summary>/az, /en/services/startup</summary>
    public static string PagePath(string lang, string path) => $"/{lang}{(path == "/" ? "" : path)}";

    public static string PageUrl(SeoSettings settings, string lang, string path) => SiteUrl(settings) + PagePath(lang, path);

    // ---------------------------------------------------------------- meta of one page

    private static readonly string[] Sections = ["services", "products", "projects", "about", "contact"];

    /// <summary>"/en/Services/Startup/?a=1#x" → "/services/startup". Null: not a path of the site.</summary>
    public static string NormalizePath(string? path)
    {
        var value = (path ?? "/").Split('?', '#')[0];
        try { value = Uri.UnescapeDataString(value); } catch (UriFormatException) { /* keep as is */ }
        var segments = value.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => s.ToLowerInvariant()).ToList();
        if (segments.Count > 0 && Languages.Contains(segments[0]) && !Sections.Contains(segments[0]))
            segments.RemoveAt(0);
        return segments.Count == 0 ? "/" : "/" + string.Join('/', segments);
    }

    public static SiteMetaDTO ResolveMeta(SeoSnapshot data, string? langInput, string? pathInput)
    {
        var lang = NormalizeLanguage(langInput);
        var path = NormalizePath(pathInput);
        var settings = data.Settings;
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        string title = settings.DefaultTitle.Get(lang);
        string description = settings.DefaultDescription.Get(lang);
        string? image = settings.OgImageUrl;
        string? imageAlt = settings.OgImageAlt.Get(lang);
        var found = true;
        var canonicalPath = path;

        string PageTitle(PageKey key, ref string t, ref string d)
        {
            var page = data.Pages.FirstOrDefault(p => p.Page == key);
            if (page is not null)
            {
                if (!string.IsNullOrWhiteSpace(page.MetaTitle.Get(lang))) t = page.MetaTitle.Get(lang);
                if (!string.IsNullOrWhiteSpace(page.MetaDescription.Get(lang))) d = page.MetaDescription.Get(lang);
            }
            return t;
        }

        switch (segments)
        {
            case []:
                PageTitle(PageKey.Home, ref title, ref description);
                break;
            case ["about"]:
                PageTitle(PageKey.About, ref title, ref description);
                break;
            case ["contact"]:
                PageTitle(PageKey.Contact, ref title, ref description);
                break;
            case ["services"]:
                PageTitle(PageKey.Services, ref title, ref description);
                break;
            case ["products"]:
                PageTitle(PageKey.Products, ref title, ref description);
                break;
            case ["projects"]:
                PageTitle(PageKey.Projects, ref title, ref description);
                break;
            case ["services", var slug]:
            {
                var service = data.Services.FirstOrDefault(s => s.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
                if (service is null) { found = false; break; }
                canonicalPath = $"/services/{service.Slug}";
                title = Pick(service.MetaTitle.Get(lang), $"{service.Title.Get(lang)} · {settings.SiteName}");
                description = Pick(service.MetaDescription.Get(lang), service.Text.Get(lang), description);
                break;
            }
            case ["products", var slug]:
            {
                var product = data.Products.FirstOrDefault(s => s.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
                if (product is null) { found = false; break; }
                canonicalPath = $"/products/{product.Slug}";
                title = Pick(product.MetaTitle.Get(lang), $"{product.Name} — {product.Tag.Get(lang)} · {settings.SiteName}");
                description = Pick(product.MetaDescription.Get(lang), product.Text.Get(lang), description);
                break;
            }
            case ["projects", var slug]:
            {
                var project = FindProject(data.Projects, slug);
                if (project is null) { found = false; break; }
                canonicalPath = $"/projects/{project.Slug}";
                title = Pick(project.MetaTitle.Get(lang), $"{project.Title} · {settings.SiteName}");
                description = Pick(project.MetaDescription.Get(lang), project.Subtitle, project.Description, description);
                image = Pick(project.ImageUrl, image ?? string.Empty);
                imageAlt = Pick(project.ImageAlt.Get(lang), project.Title);
                break;
            }
            default:
                found = false;
                break;
        }

        if (!found)
        {
            title = $"404 · {settings.SiteName}";
            canonicalPath = path;
        }

        image = Pick(image ?? string.Empty, SiteUrl(settings) + "/brand/alincasoft-icon.png");
        var alternates = found
            ? Languages.Select(l => new SiteAlternateDTO(l, PageUrl(settings, l, canonicalPath))).ToList()
            : [];
        if (found) alternates.Add(new SiteAlternateDTO("x-default", PageUrl(settings, DefaultLanguage, canonicalPath)));

        return new SiteMetaDTO(
            found, lang, path, Shorten(title, 120), Shorten(description, DescriptionLength),
            PageUrl(settings, lang, canonicalPath), image, string.IsNullOrWhiteSpace(imageAlt) ? null : imageAlt,
            settings.FaviconUrl, Locale(lang), settings.SiteName, NoIndex: !found, alternates,
            [Organization(settings, data.Contact)]);
    }

    /// <summary>The slug; old links "title-12345678" (end of the id) still find the project.</summary>
    private static Project? FindProject(IReadOnlyList<Project> projects, string slug) =>
        projects.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase))
        ?? projects.FirstOrDefault(p => slug.EndsWith("-" + p.Id.ToString()[..8], StringComparison.OrdinalIgnoreCase));

    private static string Pick(params string[] values) => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;

    /// <summary>One line, cut at a word boundary with an ellipsis.</summary>
    public static string Shorten(string? text, int max)
    {
        var value = Whitespace().Replace(text ?? string.Empty, " ").Trim();
        if (value.Length <= max) return value;
        var cut = value[..(max - 1)];
        var space = cut.LastIndexOf(' ');
        if (space > max / 2) cut = cut[..space];
        return cut.TrimEnd(' ', ',', '.', ';', ':', '-', '—') + "…";
    }

    // ---------------------------------------------------------------- Organization JSON-LD

    public static Dictionary<string, object?> Organization(SeoSettings settings, ContactInfo? contact)
    {
        var site = SiteUrl(settings);
        var organization = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Organization",
            ["name"] = settings.SiteName,
            ["url"] = site,
            ["logo"] = string.IsNullOrWhiteSpace(settings.LogoUrl) ? site + "/brand/alincasoft-icon.png" : settings.LogoUrl
        };

        if (contact is null) return organization;

        if (!string.IsNullOrWhiteSpace(contact.Email)) organization["email"] = contact.Email;
        if (!string.IsNullOrWhiteSpace(contact.PhoneNumber)) organization["telephone"] = contact.PhoneNumber;
        if (!string.IsNullOrWhiteSpace(contact.Address))
            organization["address"] = new Dictionary<string, object?> { ["@type"] = "PostalAddress", ["streetAddress"] = contact.Address };

        var contactPoint = new Dictionary<string, object?> { ["@type"] = "ContactPoint", ["contactType"] = "customer support" };
        if (!string.IsNullOrWhiteSpace(contact.Email)) contactPoint["email"] = contact.Email;
        if (!string.IsNullOrWhiteSpace(contact.PhoneNumber)) contactPoint["telephone"] = contact.PhoneNumber;
        if (contactPoint.Count > 2) organization["contactPoint"] = new[] { contactPoint };

        var sameAs = new[] { contact.Instagram, contact.Facebook, contact.LinkedIn, contact.YouTube, contact.GitHub }
            .Where(link => !string.IsNullOrWhiteSpace(link)).Select(link => link!.Trim()).ToArray();
        if (sameAs.Length > 0) organization["sameAs"] = sameAs;

        return organization;
    }

    // ---------------------------------------------------------------- sitemap.xml and robots.txt

    private sealed record Entry(string Path, DateTime? LastModified);

    public static string Sitemap(SeoSnapshot data)
    {
        static DateTime? Latest(IEnumerable<AuditableEntity> items) =>
            items.Select(x => x.LastModifiedAt ?? x.CreatedAt).DefaultIfEmpty().Max() is var max && max == default ? null : max;

        var entries = new List<Entry>
        {
            new("/", null),
            new("/services", Latest(data.Services)),
            new("/products", Latest(data.Products)),
            new("/projects", Latest(data.Projects)),
            new("/about", null),
            new("/contact", null)
        };
        entries.AddRange(data.Services.Select(x => new Entry($"/services/{x.Slug}", x.LastModifiedAt ?? x.CreatedAt)));
        entries.AddRange(data.Products.Select(x => new Entry($"/products/{x.Slug}", x.LastModifiedAt ?? x.CreatedAt)));
        entries.AddRange(data.Projects.Where(x => x.Slug.Length > 0).Select(x => new Entry($"/projects/{x.Slug}", x.LastModifiedAt ?? x.CreatedAt)));

        const string xhtml = "http://www.w3.org/1999/xhtml";
        var output = new StringBuilder();
        using (var xml = XmlWriter.Create(output, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false), OmitXmlDeclaration = false }))
        {
            xml.WriteStartDocument();
            xml.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
            xml.WriteAttributeString("xmlns", "xhtml", null, xhtml);

            foreach (var lang in Languages)
            foreach (var entry in entries)
            {
                xml.WriteStartElement("url");
                xml.WriteElementString("loc", PageUrl(data.Settings, lang, entry.Path));
                if (entry.LastModified is { } modified)
                    xml.WriteElementString("lastmod", modified.ToUniversalTime().ToString("yyyy-MM-dd"));

                foreach (var alternate in Languages)
                    WriteAlternate(xml, xhtml, alternate, PageUrl(data.Settings, alternate, entry.Path));
                WriteAlternate(xml, xhtml, "x-default", PageUrl(data.Settings, DefaultLanguage, entry.Path));
                xml.WriteEndElement();
            }

            xml.WriteEndElement();
            xml.WriteEndDocument();
        }

        return output.ToString();
    }

    private static void WriteAlternate(XmlWriter xml, string ns, string lang, string href)
    {
        xml.WriteStartElement("xhtml", "link", ns);
        xml.WriteAttributeString("rel", "alternate");
        xml.WriteAttributeString("hreflang", lang);
        xml.WriteAttributeString("href", href);
        xml.WriteEndElement();
    }

    /// <summary>The API is not blocked: Google reads it to render the pages.</summary>
    public static string Robots(SeoSettings settings) =>
        $"User-agent: *\nAllow: /\n\nSitemap: {SiteUrl(settings)}/sitemap.xml\n";

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
