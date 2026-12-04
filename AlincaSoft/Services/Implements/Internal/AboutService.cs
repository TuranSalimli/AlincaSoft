using AlincaSoftApi.Context;
using AlincaSoftApi.DTOs.About;
using AlincaSoftApi.Entities;
using AlincaSoftApi.Services.Interfaces.External;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Services.Implements.Internal
{
    public class AboutService : IAboutService
    {
        private readonly AlincaSoftDbContext _context;
        private readonly IFileService _fileService;

        public AboutService(AlincaSoftDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<AboutGetDto> CreateAsync(AboutCreateDto dto)
        {
            string? imageUrl = null;

            try
            {
                if (dto.Image is { Length: > 0 })
                    imageUrl = await _fileService.SaveImageAsync(dto.Image, "Abouts");

                var about = new About
                {
                    Title = dto.Title,
                    Subtitle = dto.Subtitle,
                    ImageUrl = imageUrl
                };

                await _context.Abouts.AddAsync(about);
                await _context.SaveChangesAsync();

                return ToDto(about);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(imageUrl))
                    await _fileService.DeleteImageAsync(imageUrl);

                throw;
            }
        }

        public async Task<IEnumerable<AboutGetDto>> GetAllAsync()
        {
            return await _context.Abouts
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new AboutGetDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Subtitle = x.Subtitle,
                    ImageUrl = x.ImageUrl,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<AboutGetDto?> GetByIdAsync(Guid id)
        {
            var about = await _context.Abouts
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            return about is null ? null : ToDto(about);
        }

        public async Task<AboutGetDto?> UpdateAsync(Guid id, AboutUpdateDto dto)
        {
            var about = await _context.Abouts
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (about is null)
                return null;

            var oldImageUrl = about.ImageUrl;
            string? newImageUrl = null;

            try
            {
                if (dto.Image is { Length: > 0 })
                {
                    newImageUrl = await _fileService.SaveImageAsync(dto.Image, "Abouts");
                    about.ImageUrl = newImageUrl;
                }

                about.Title = dto.Title;
                about.Subtitle = dto.Subtitle;
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(oldImageUrl) && newImageUrl is not null)
                    await _fileService.DeleteImageAsync(oldImageUrl);

                return ToDto(about);
            }
            catch
            {
                if (newImageUrl is not null)
                    await _fileService.DeleteImageAsync(newImageUrl);

                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var about = await _context.Abouts
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (about is null)
                return false;

            about.IsDeleted = true;
            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(about.ImageUrl))
                await _fileService.DeleteImageAsync(about.ImageUrl);

            return true;
        }

        private static AboutGetDto ToDto(About about) => new()
        {
            Id = about.Id,
            Title = about.Title,
            Subtitle = about.Subtitle,
            ImageUrl = about.ImageUrl,
            Isdeleted = about.IsDeleted,
            CreatedAt = about.CreatedAt

        };
    }
}
