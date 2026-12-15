using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class AboutService(AlincaSoftDbContext context, IFileService fileService, IMapper mapper) : IAboutService
{
    private const string Folder = "Abouts";
    private const string ObjectName = "Haqqımızda";

    #region Read

    public async Task<Response<List<AboutGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var abouts = await context.Abouts.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);

        return Response<List<AboutGetDTO>>.GetSuccessResponse(
            mapper.Map<List<AboutGetDTO>>(abouts), "Məlumatlar uğurla əldə edildi.");
    }

    public async Task<Response<AboutGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var about = await FindAsync(id, cancellationToken);

        return Response<AboutGetDTO>.GetSuccessResponse(mapper.Map<AboutGetDTO>(about), $"{ObjectName} uğurla əldə edildi.");
    }

    #endregion

    #region Create

    public async Task<Response<AboutGetDTO>> CreateAsync(AboutPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var imageUrl = postDTO.Image is null ? null : await fileService.SaveImageAsync(postDTO.Image, Folder);
        var about = mapper.Map<About>(postDTO);
        about.ImageUrl = imageUrl;
        about.ImageAlt.CopyFrom(postDTO.ImageAlt);

        try
        {
            context.Abouts.Add(about);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (imageUrl is not null)
                await fileService.DeleteImageAsync(imageUrl);
            throw;
        }

        return Response<AboutGetDTO>.GetSuccessResponse(mapper.Map<AboutGetDTO>(about), $"{ObjectName} uğurla yaradıldı.", 201);
    }

    #endregion

    #region Update

    public async Task<Response<AboutGetDTO>> UpdateAsync(Guid id, AboutPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var about = await FindAsync(id, cancellationToken);
        var oldImageUrl = about.ImageUrl;
        var newImageUrl = putDTO.Image is null ? null : await fileService.SaveImageAsync(putDTO.Image, Folder);

        try
        {
            mapper.Map(putDTO, about);
            about.ImageUrl = newImageUrl ?? oldImageUrl;
            about.ImageAlt.CopyFrom(putDTO.ImageAlt);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (newImageUrl is not null)
                await fileService.DeleteImageAsync(newImageUrl);
            throw;
        }

        // The old file is removed only after the database points to the new one.
        if (newImageUrl is not null && oldImageUrl is not null)
            await fileService.DeleteImageAsync(oldImageUrl);

        return Response<AboutGetDTO>.GetSuccessResponse(mapper.Map<AboutGetDTO>(about), $"{ObjectName} uğurla yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var about = await FindAsync(id, cancellationToken);
        context.Abouts.Remove(about);
        await context.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(about.ImageUrl))
            await fileService.DeleteImageAsync(about.ImageUrl);

        return Response<NoContent>.GetSuccessResponse(null, $"{ObjectName} uğurla silindi.");
    }

    #endregion

    private async Task<About> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await context.Abouts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));
}
