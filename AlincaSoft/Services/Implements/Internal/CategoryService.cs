using AlincaSoftApi.Context;
using AlincaSoftApi.DTOs.Category;
using AlincaSoftApi.Entities;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Services.Implements.Internal
{
    public class CategoryService : ICategoryService
    {
        private readonly AlincaSoftDbContext _context;
        public CategoryService(AlincaSoftDbContext context)
        {
            _context = context;
        }
        public async Task<Category> CreateAsync(CategoryCreateDto dto)
        {
            Category cat = new Category
            {
                Name = dto.Name
            };
            await _context.Categories.AddAsync(cat);
            await _context.SaveChangesAsync();
            return cat;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(x=>x.Id == id);
            if (data is null) return false;
            data.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CategoryGetDto>> GetAllAsync()
        {
            return await _context.Categories.Where(x => !x.IsDeleted).Select(x => new CategoryGetDto
            {
                Id = x.Id,
                Name = x.Name,
                IsDeleted = x.IsDeleted,
                CreatedAt= x.CreatedAt

            }).ToListAsync();


        }

        public async Task<CategoryGetDto?> GetbyIdAsync(Guid id)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (data is null) return null;
            CategoryGetDto cat = new CategoryGetDto
            {
                Id = data.Id,
                Name = data.Name,
                IsDeleted = data.IsDeleted,
                CreatedAt = data.CreatedAt
            };
            return cat;

        }

        public async Task<Category> UpdateAsync(Guid id, CategoryUpdateDto dto)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (data is null) return null;
            data.Name = dto.Name;
            return data;
        }
    }
}
