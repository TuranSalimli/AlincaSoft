using AlincaSoftApi.DTOs.About;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutsController(IAboutService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await service.GetAllAsync());
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var about = await service.GetByIdAsync(id);
            return about is null ? NotFound() : Ok(about);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] AboutCreateDto dto)
        {
            var about = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = about.Id }, about);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] AboutUpdateDto dto)
        {
            var about = await service.UpdateAsync(id, dto);
            return about is null ? NotFound() : Ok(about);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            return await service.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
