using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

/// <summary>/sitemap.xml and /robots.txt. They are built from the database on every request, so new content appears at once.</summary>
[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public class SeoFilesController(ISeoService seoService) : ControllerBase
{
    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Sitemap(CancellationToken cancellationToken = default)
    {
        var xml = await seoService.GetSitemapAsync(cancellationToken);
        Response.Headers.CacheControl = "public, max-age=300";
        return Content(xml, "application/xml; charset=utf-8");
    }

    [HttpGet("/robots.txt")]
    public async Task<IActionResult> Robots(CancellationToken cancellationToken = default)
    {
        var text = await seoService.GetRobotsAsync(cancellationToken);
        Response.Headers.CacheControl = "public, max-age=300";
        return Content(text, "text/plain; charset=utf-8");
    }
}
