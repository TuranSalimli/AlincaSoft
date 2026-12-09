using AlincaSoftApi.DTOs.BlogDTOs;

namespace AlincaSoftApi.Abstractions.InternalService
{
    public interface IBlogService:ICrudService<BlogGetDTO,BlogPostDTO,BlogPutDTO>
    {
    }
}
