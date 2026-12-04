using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AlincaSoftApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting(RateLimitPolicies.Contact)]
public class ContactUssController(IContactUsService contactUsService) : ControllerBase
{
    [HttpPost]
    [HttpPost("question")]
    public async Task<IActionResult> SendQuestion(QuestionPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await contactUsService.SendQuestionAsync(postDTO, cancellationToken);
        return Ok(response);
    }

    [HttpPost("apply")]
    public async Task<IActionResult> Apply(ApplicationPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var response = await contactUsService.SendApplicationAsync(postDTO, cancellationToken);
        return Ok(response);
    }
}
