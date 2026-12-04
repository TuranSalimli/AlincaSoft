using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ContentBlockService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<ContentBlock, ContentBlockGetDTO, ContentBlockPostDTO, ContentBlockPutDTO>(context, mapper), IContentBlockService
{
    protected override string ObjectName => "Mətn bloku";
}
