using AlincaSoftApi.DTOs.Projects;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // GET: api/Projects
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllAsync();

            return Ok(projects);
        }

        // GET: api/Projects/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var project = await _projectService.GetByIdAsync(id);

            if (project is null)
                return NotFound("Layihə tapılmadı.");

            return Ok(project);
        }

        // POST: api/Projects
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] ProjectCreateDto dto)
        {
            var project = await _projectService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = project.Id },
                project);
        }

        // PUT: api/Projects/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromForm] ProjectUpdateDto dto)
        {
            var project = await _projectService.UpdateAsync(id, dto);

            if (project is null)
                return NotFound("Layihə tapılmadı.");

            return Ok(project);
        }

        // DELETE: api/Projects/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _projectService.DeleteAsync(id);

            if (!result)
                return NotFound("Layihə tapılmadı.");

            return Ok("Layihə uğurla silindi.");
        }

        // DELETE: api/Projects/images/{imageId}
        [HttpDelete("images/{imageId:guid}")]
        public async Task<IActionResult> DeleteImage(Guid imageId)
        {
            var result = await _projectService.DeleteImageAsync(imageId);

            if (!result)
                return NotFound("Şəkil tapılmadı.");

            return Ok("Şəkil uğurla silindi.");
        }
    }
}