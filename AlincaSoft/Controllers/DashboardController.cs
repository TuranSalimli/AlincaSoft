using AlincaSoftApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

[Route("api/dashboard")]
[ApiController]
[Authorize(Policy = Policies.Staff)]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("content-stats")]
    [Authorize(Policy = Permissions.Dashboard)]
    public async Task<IActionResult> GetContentStats(CancellationToken cancellationToken = default)
    {
        var result = await dashboardService.GetContentStatsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("message-stats")]
    [Authorize(Policy = Permissions.Dashboard)]
    public async Task<IActionResult> GetMessageStats(CancellationToken cancellationToken = default)
    {
        var result = await dashboardService.GetMessageStatsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("latest-messages")]
    [Authorize(Policy = Permissions.Messages)]
    public async Task<IActionResult> GetLatestMessages(CancellationToken cancellationToken = default)
    {
        var result = await dashboardService.GetLatestMessagesAsync(cancellationToken);
        return Ok(result);
    }
}
