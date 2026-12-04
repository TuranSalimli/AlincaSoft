using AlincaSoftApi.Context;
using AlincaSoftApi.DTOs.Projects;
using AlincaSoftApi.Entities;
using AlincaSoftApi.Services.Implements.External;
using AlincaSoftApi.Services.Interfaces.External;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Services.Implements.Internal
{
    public class ProjectService : IProjectService
    {
        private readonly AlincaSoftDbContext _context;
        private readonly IFileService _file;
        public ProjectService(AlincaSoftDbContext context, IFileService file)
        {
            _context = context;
            _file = file;
        }
        public async Task<ProjectGetDto> CreateAsync(ProjectCreateDto dto)
        {
            var cat = await _context.Categories.FirstOrDefaultAsync(x => x.Id == dto.CategoryId && !x.IsDeleted);
            if (cat is null)
                throw new Exception("Kategoriya Tapilmadi");
            var mainImage = await _file.SaveImageAsync(dto.Image, "ProjectImages");
            var project = new Project
            {
                CategoryId = dto.CategoryId,
                Title = dto.Title,
                Subtitle = dto.Subtitle,
                Description = dto.Description,
                Link = dto.Link,
                ImageUrl = mainImage
            };
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            if (dto.Images is not null && dto.Images.Any())
            {
                foreach (var img in dto.Images)
                {
                    var imageUrl = await _file.SaveImageAsync(img, "ProjectImages");
                    var pimg = new ProjectImage
                    {
                        ProjectId = project.Id,
                        ImageUrl = imageUrl
                    };
                    await _context.ProjectImages.AddAsync(pimg);
                }
                await _context.SaveChangesAsync();
            }
            return await GetByIdAsync(project.Id)
                ?? throw new Exception("Layihe yaradildi amma melumatlar elde edilmedi");
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var data = await _context.Projects.FirstOrDefaultAsync(x => x.Id == id);
            if (data is null) return false;
            data.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProjectGetDto>> GetAllAsync()
        {
            return await _context.Projects.AsNoTracking().Where(x => !x.IsDeleted)
                .Include(x=>x.Category)
                .Include(x => x.ProjectImages.Where(x => !x.IsDeleted))
                .Select(x => new ProjectGetDto
                {
                    Id = x.Id,
                    CategoryId = x.CategoryId,
                    CategoryName= x.Category.Name,
                    Title = x.Title,
                    Subtitle = x.Subtitle,
                    Description = x.Description,
                    Link = x.Link,
                    ImageUrl =x.ImageUrl,
                    Images = x.ProjectImages.Where(x=>!x.IsDeleted)
                    .Select(x=> new ProjectsImageGetDto
                    {
                        Id = x.Id,
                        ImageUrl = x.ImageUrl
                    })
                    .ToList(),
                    CreatedAt = x.CreatedAt
                }).ToListAsync();

        }

        public async Task<ProjectGetDto?> GetByIdAsync(Guid id)
        {
            return await _context.Projects.Where(x => x.Id == id)
                  .Include(x => x.Category)
                  .Include(x => x.ProjectImages.Where(x => !x.IsDeleted))
                  .Select(x => new ProjectGetDto
                  {
                      Id = x.Id,
                      CategoryId = x.CategoryId,
                      CategoryName = x.Category.Name,
                      Title = x.Title,
                      Subtitle = x.Subtitle,
                      Description = x.Description,
                      Link = x.Link,
                      ImageUrl = x.ImageUrl,
                      Images = x.ProjectImages
                          .Where(i => !i.IsDeleted)
                          .Select(i =>new ProjectsImageGetDto
                          {
                              Id = i.Id,
                              ImageUrl = i.ImageUrl
                          })
                          .ToList(),
                      CreatedAt = x.CreatedAt
                  }).FirstOrDefaultAsync();
                
        }

        public async Task<ProjectGetDto?> UpdateAsync(Guid id, ProjectUpdateDto dto)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (project is null)
                return null;

            var categoryExists = await _context.Categories
                .AnyAsync(x => x.Id == dto.CategoryId && !x.IsDeleted);

            if (!categoryExists)
                throw new Exception("Kateqoriya tapılmadı.");

            project.CategoryId = dto.CategoryId;
            project.Title = dto.Title;
            project.Subtitle = dto.Subtitle;
            project.Description = dto.Description;
            project.Link = dto.Link;

            if (dto.Image is { Length: > 0 })
            {
                var oldImageUrl = project.ImageUrl;

                var newImageUrl = await _file.SaveImageAsync(dto.Image,"ProjectImages");

                project.ImageUrl = newImageUrl;

                if (!string.IsNullOrWhiteSpace(oldImageUrl))
                    await _file.DeleteImageAsync(oldImageUrl);
            }

            if (dto.Images is { Count: > 0 })
            {
                foreach (var image in dto.Images)
                {
                    var imageUrl = await _file.SaveImageAsync(image, "ProjectImages");

                    var projectImage = new ProjectImage
                    {
                        ProjectId = project.Id,
                        ImageUrl = imageUrl
                    };

                    await _context.ProjectImages.AddAsync(projectImage);
                }
            }

            await _context.SaveChangesAsync();

            return await GetByIdAsync(project.Id);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(project.Id);
        }


        public async Task<bool> DeleteImageAsync(Guid imageId)
        {
            var image = await _context.ProjectImages
                .FirstOrDefaultAsync(x =>
                    x.Id == imageId &&
                    !x.IsDeleted);

            if (image is null)
                return false;

            image.IsDeleted = true;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(image.ImageUrl))
                await _file.DeleteImageAsync(image.ImageUrl);

            return true;
        }
    }
}
