using AlincaSoftApi.Validators;
using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ProjectService(AlincaSoftDbContext context, IFileService fileService, IMapper mapper) : IProjectService
{
    private const string Folder = "ProjectImages";
    private const string ObjectName = "Layihə";

    #region Read

    public async Task<Response<List<ProjectGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var projects = await mapper
            .ProjectTo<ProjectGetDTO>(context.Projects.AsNoTracking().OrderByDescending(x => x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Response<List<ProjectGetDTO>>.GetSuccessResponse(projects, "Layihələr uğurla əldə edildi.");
    }

    public async Task<Response<ProjectGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await GetDtoAsync(id, cancellationToken);

        return Response<ProjectGetDTO>.GetSuccessResponse(project, "Layihə uğurla əldə edildi.");
    }

    #endregion

    #region Create

    public async Task<Response<ProjectGetDTO>> CreateAsync(ProjectPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(postDTO.CategoryId, cancellationToken);
        var image = postDTO.Image ?? throw new BadRequestException("Əsas şəkil mütləq əlavə edilməlidir.");
        var uploaded = new List<string>();
        Project project;

        try
        {
            project = new Project
            {
                CategoryId = postDTO.CategoryId,
                Title = postDTO.Title.Trim(),
                Subtitle = postDTO.Subtitle.Trim(),
                Description = postDTO.Description.Trim(),
                Link = postDTO.Link?.Trim() ?? string.Empty,
                ImageUrl = await UploadAsync(image, uploaded)
            };

            foreach (var galleryImage in postDTO.Images ?? [])
                project.ProjectImages.Add(new ProjectImage { ImageUrl = await UploadAsync(galleryImage, uploaded) });

            context.Projects.Add(project);
            await context.SaveChangesAsync(cancellationToken); // project and gallery are saved in one transaction
        }
        catch
        {
            await DeleteFilesAsync(uploaded);
            throw;
        }

        var projectGetDTO = await GetDtoAsync(project.Id, cancellationToken);

        return Response<ProjectGetDTO>.GetSuccessResponse(projectGetDTO, "Layihə uğurla yaradıldı.", 201);
    }

    #endregion

    #region Update

    public async Task<Response<ProjectGetDTO>> UpdateAsync(
        Guid id, ProjectPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var project = await FindAsync(id, cancellationToken);
        await EnsureCategoryExistsAsync(putDTO.CategoryId, cancellationToken);

        if (project.ProjectImages.Count + (putDTO.Images?.Count ?? 0) > ProjectPostDTOValidator.MaxGalleryImages)
            throw new BadRequestException(
                $"Layihədə maksimum {ProjectPostDTOValidator.MaxGalleryImages} əlavə şəkil ola bilər.");

        var uploaded = new List<string>();
        string? replacedImageUrl = null;

        try
        {
            project.CategoryId = putDTO.CategoryId;
            project.Title = putDTO.Title.Trim();
            project.Subtitle = putDTO.Subtitle.Trim();
            project.Description = putDTO.Description.Trim();
            project.Link = putDTO.Link?.Trim() ?? string.Empty;

            if (putDTO.Image is not null)
            {
                replacedImageUrl = project.ImageUrl;
                project.ImageUrl = await UploadAsync(putDTO.Image, uploaded);
            }

            foreach (var galleryImage in putDTO.Images ?? [])
            {
                context.ProjectImages.Add(new ProjectImage
                {
                    ProjectId = project.Id,
                    ImageUrl = await UploadAsync(galleryImage, uploaded)
                });
            }

            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await DeleteFilesAsync(uploaded);
            throw;
        }

        // Old files are removed only after the database points to the new ones.
        if (!string.IsNullOrWhiteSpace(replacedImageUrl))
            await fileService.DeleteImageAsync(replacedImageUrl);

        var projectGetDTO = await GetDtoAsync(id, cancellationToken);

        return Response<ProjectGetDTO>.GetSuccessResponse(projectGetDTO, "Layihə uğurla yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await FindAsync(id, cancellationToken);
        var urls = project.ProjectImages.Select(x => x.ImageUrl).Append(project.ImageUrl).ToList();

        context.ProjectImages.RemoveRange(project.ProjectImages);
        context.Projects.Remove(project);
        await context.SaveChangesAsync(cancellationToken);

        await DeleteFilesAsync(urls);

        return Response<NoContent>.GetSuccessResponse(null, "Layihə uğurla silindi.");
    }

    public async Task<Response<NoContent>> DeleteImageAsync(Guid imageId, CancellationToken cancellationToken = default)
    {
        var image = await context.ProjectImages.FirstOrDefaultAsync(x => x.Id == imageId, cancellationToken)
                    ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound("Şəkil"));

        context.ProjectImages.Remove(image);
        await context.SaveChangesAsync(cancellationToken);
        await fileService.DeleteImageAsync(image.ImageUrl);

        return Response<NoContent>.GetSuccessResponse(null, "Şəkil uğurla silindi.");
    }

    #endregion

    private async Task<Project> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await context.Projects.Include(x => x.ProjectImages).FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));

    private async Task<ProjectGetDTO> GetDtoAsync(Guid id, CancellationToken cancellationToken) =>
        await mapper.ProjectTo<ProjectGetDTO>(context.Projects.AsNoTracking().Where(x => x.Id == id))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));

    private async Task EnsureCategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        if (!await context.Categories.AnyAsync(x => x.Id == categoryId, cancellationToken))
            throw new BadRequestException(ExceptionMessages.ObjectNotFound("Kateqoriya"));
    }

    private async Task<string> UploadAsync(IFormFile file, List<string> uploaded)
    {
        var url = await fileService.SaveImageAsync(file, Folder);
        uploaded.Add(url);
        return url;
    }

    private async Task DeleteFilesAsync(IEnumerable<string> urls)
    {
        foreach (var url in urls)
            await fileService.DeleteImageAsync(url);
    }
}
