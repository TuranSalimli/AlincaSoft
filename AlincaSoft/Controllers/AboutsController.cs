using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AboutsController(IAboutService aboutService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var response = await aboutService.GetAllAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await aboutService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }
}
