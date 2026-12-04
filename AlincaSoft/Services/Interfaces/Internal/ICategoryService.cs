using AlincaSoftApi.DTOs.Category;
using AlincaSoftApi.Entities;

namespace AlincaSoftApi.Services.Interfaces.Internal
{
    public interface ICategoryService
    {
        Task<Category> CreateAsync(CategoryCreateDto dto);
        Task<Category> UpdateAsync(Guid id,CategoryUpdateDto dto);
        Task<IEnumerable<CategoryGetDto>> GetAllAsync();
        Task<CategoryGetDto?> GetbyIdAsync(Guid id);
        Task<bool> DeleteAsync(Guid id);
    }
}
