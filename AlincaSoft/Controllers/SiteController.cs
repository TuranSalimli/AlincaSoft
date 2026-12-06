using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

/// <summary>Read-only, single-language content for the landing page. lang = az | en | ru.</summary>
[Route("api/site")]
[ApiController]
public class SiteController(ISiteService siteService) : ControllerBase
{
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
    public async Task<IActionResult> GetPartners(CancellationToken cancellationToken = default)
    {
        var response = await siteService.GetPartnersAsync(cancellationToken);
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
