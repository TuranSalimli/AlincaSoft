
using AlincaSoftApi.Abstractions.InternalService;
using AlincaSoftApi.DTOs.BlogDTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Concretes.InternalService;

public class BlogService(
    AlincaSoftDbContext context,
    IFileService fileService,
    IMapper mapper) : IBlogService
{
    private const string Folder = "Blogs";
    private const string ObjectName = "Blog";

    #region Read

    public async Task<Response<List<BlogGetDTO>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var entities = await context.Blogs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
        var blogs = mapper.Map<List<BlogGetDTO>>(entities);

        return Response<List<BlogGetDTO>>.GetSuccessResponse(
            blogs, "Bloglar uğurla əldə edildi.");
    }

    public async Task<Response<BlogGetDTO>> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var blog = await GetDtoAsync(id, cancellationToken);

        return Response<BlogGetDTO>.GetSuccessResponse(
            blog, "Blog uğurla əldə edildi.");
    }

    #endregion

    #region Create

    public async Task<Response<BlogGetDTO>> CreateAsync(
        BlogPostDTO postDTO,
        CancellationToken cancellationToken = default)
    {
        var image = postDTO.Image
            ?? throw new BadRequestException("Şəkil mütləq əlavə edilməlidir.");

        var imageUrl = await fileService.SaveImageAsync(image, Folder);

        Blog blog;

        try
        {
            blog = new Blog
            {
                Title = postDTO.Title.Trim(),
                Subtitle = string.IsNullOrWhiteSpace(postDTO.Subtitle)
                    ? null
                    : postDTO.Subtitle.Trim(),
                Description = postDTO.Description.Trim(),
                ImageUrl = imageUrl
            };
            blog.ImageAlt.CopyFrom(postDTO.ImageAlt);

            context.Blogs.Add(blog);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await fileService.DeleteImageAsync(imageUrl);
            throw;
        }

        var blogGetDTO = await GetDtoAsync(blog.Id, cancellationToken);

        return Response<BlogGetDTO>.GetSuccessResponse(
            blogGetDTO, "Blog uğurla yaradıldı.", 201);
    }

    #endregion

    #region Update

    public async Task<Response<BlogGetDTO>> UpdateAsync(
        Guid id,
        BlogPutDTO putDTO,
        CancellationToken cancellationToken = default)
    {
        var blog = await FindAsync(id, cancellationToken);

        string? newImageUrl = null;
        string? replacedImageUrl = null;

        try
        {
            blog.Title = putDTO.Title.Trim();

            blog.Subtitle = string.IsNullOrWhiteSpace(putDTO.Subtitle)
                ? null
                : putDTO.Subtitle.Trim();

            blog.Description = putDTO.Description.Trim();
            blog.ImageAlt.CopyFrom(putDTO.ImageAlt);

            if (putDTO.Image is not null)
            {
                replacedImageUrl = blog.ImageUrl;

                newImageUrl = await fileService.SaveImageAsync(
                    putDTO.Image, Folder);

                blog.ImageUrl = newImageUrl;
            }

            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (newImageUrl is not null)
                await fileService.DeleteImageAsync(newImageUrl);

            throw;
        }

        if (!string.IsNullOrWhiteSpace(replacedImageUrl))
            await fileService.DeleteImageAsync(replacedImageUrl);

        var blogGetDTO = await GetDtoAsync(id, cancellationToken);

        return Response<BlogGetDTO>.GetSuccessResponse(
            blogGetDTO, "Blog uğurla yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var blog = await FindAsync(id, cancellationToken);
        var imageUrl = blog.ImageUrl;

        context.Blogs.Remove(blog);
        await context.SaveChangesAsync(cancellationToken);

        await fileService.DeleteImageAsync(imageUrl);

        return Response<NoContent>.GetSuccessResponse(
            null, "Blog uğurla silindi.");
    }

    #endregion

    #region Private Methods

    private async Task<Blog> FindAsync(
        Guid id, CancellationToken cancellationToken) =>
        await context.Blogs.FirstOrDefaultAsync(
            x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(
            ExceptionMessages.ObjectNotFound(ObjectName));

    private async Task<BlogGetDTO> GetDtoAsync(
        Guid id, CancellationToken cancellationToken) =>
        mapper.Map<BlogGetDTO>(
            await context.Blogs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException(
                ExceptionMessages.ObjectNotFound(ObjectName)));

    #endregion
}
