using AlincaSoftApi.DTOs.About;

namespace AlincaSoftApi.Services.Interfaces.Internal
{
    public interface IAboutService
    {
        Task<AboutGetDto> CreateAsync(AboutCreateDto dto);
        Task<IEnumerable<AboutGetDto>> GetAllAsync();
        Task<AboutGetDto?> GetByIdAsync(Guid id);
        Task<AboutGetDto?> UpdateAsync(Guid id, AboutUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
