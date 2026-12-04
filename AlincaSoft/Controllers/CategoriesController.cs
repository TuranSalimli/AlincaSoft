using AlincaSoftApi.DTOs.Category;
using AlincaSoftApi.Services.Implements.Internal;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AlincaSoftApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;
        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetbyIdAsync(id);

            if (result == null)
                return NotFound("Kateqoriya tapılmadı.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            Guid id, CategoryUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id,dto);

            if (result is null)
                return NotFound("Kateqoriya tapılmadı.");

            return Ok("Kateqoriya uğurla yeniləndi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                    return NotFound("Kateqoriya tapılmadı.");

                return Ok("Kateqoriya uğurla silindi.");
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}