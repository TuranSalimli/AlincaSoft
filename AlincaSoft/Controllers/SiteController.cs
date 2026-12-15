using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

/// <summary>Read-only, single-language content for the landing page. lang = az | en | ru.</summary>
[Route("api/site")]
[ApiController]
public class SiteController(ISiteService siteService, ISeoService seoService) : ControllerBase
{
    /// <summary>Title, description, canonical, hreflang, share image and JSON-LD of one page (path without the language: /services/startup).</summary>
    [HttpGet("meta")]
    public async Task<IActionResult> GetMeta([FromQuery] string? lang, [FromQuery] string? path, CancellationToken cancellationToken = default)
    {
        var response = await seoService.GetMetaAsync(lang, path, cancellationToken);
        Response.Headers.CacheControl = "public, max-age=60";
        return Ok(response);
    }

    [HttpGet("services")]
    public async Task<IActionResult> GetServices([FromQuery] string? lang, CancellationToken cancellationToken = default)
    {
        var response = await siteService.GetServicesAsync(lang, cancellationToken);
        return Ok(response);
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] string? lang, CancellationToken cancellationToken = default)
    {
        var response = await siteService.GetProductsAsync(lang, cancellationToken);
        return Ok(response);
    }

    [HttpGet("partners")]
    public async Task<IActionResult> GetPartners([FromQuery] string? lang, CancellationToken cancellationToken = default)
    {
        var response = await siteService.GetPartnersAsync(lang, cancellationToken);
        return Ok(response);
    }

    [HttpGet("about")]
    public async Task<IActionResult> GetAbout([FromQuery] string? lang, CancellationToken cancellationToken = default)
    {
        var response = await siteService.GetAboutAsync(lang, cancellationToken);
        return Ok(response);
    }

    [HttpGet("content")]
    public async Task<IActionResult> GetContent([FromQuery] string? lang, CancellationToken cancellationToken = default)
    {
        var response = await siteService.GetContentAsync(lang, cancellationToken);
        return Ok(response);
    }
}
