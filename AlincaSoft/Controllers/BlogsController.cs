using AlincaSoftApi.Abstractions.InternalService;
using AlincaSoftApi.Concretes.InternalService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController(IBlogService blogService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
        {
            var response = await blogService.GetAllAsync(cancellationToken);
            return Ok(response);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id ,CancellationToken cancellationToken)
        {
            var response = await blogService.GetByIdAsync(id, cancellationToken);
            return Ok(response);
        }
    }
}
