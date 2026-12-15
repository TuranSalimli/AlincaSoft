using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ServiceService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<Service, ServiceGetDTO, ServicePostDTO, ServicePutDTO>(context, mapper), IServiceService
{
    protected override string ObjectName => "Xidmət";

    protected override async Task EnsureCanSaveAsync(Service entity, CancellationToken cancellationToken)
    {
        entity.Slug = await SlugHelper.ResolveAsync(
            entity.Slug, [entity.Title.Az, entity.Title.En, entity.Title.Ru], "service", ObjectName,
            slug => Context.Services.AnyAsync(x => x.Slug == slug && x.Id != entity.Id, cancellationToken));
    }
}
