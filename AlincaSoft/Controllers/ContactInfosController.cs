using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactInfosController(IContactInfoService contactInfoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetContactInfo(CancellationToken cancellationToken = default)
    {
        var response = await contactInfoService.GetContactInfoAsync(cancellationToken);
        return Ok(response);
    }
}
