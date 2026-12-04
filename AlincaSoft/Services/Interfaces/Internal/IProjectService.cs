using AlincaSoftApi.DTOs.Projects;

namespace AlincaSoftApi.Services.Interfaces.Internal
{
    public interface IProjectService
    {
        Task<ProjectGetDto> CreateAsync(ProjectCreateDto dto);
        Task<List<ProjectGetDto>> GetAllAsync();
        Task<ProjectGetDto?> GetByIdAsync(Guid id);
        Task<ProjectGetDto?> UpdateAsync(Guid id, ProjectUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> DeleteImageAsync(Guid imageId);
    }
}
