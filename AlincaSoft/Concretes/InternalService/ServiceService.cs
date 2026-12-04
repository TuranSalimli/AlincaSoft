using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ServiceService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<Service, ServiceGetDTO, ServicePostDTO, ServicePutDTO>(context, mapper), IServiceService
{
    protected override string ObjectName => "Xidmət";

    protected override async Task EnsureCanSaveAsync(Service entity, CancellationToken cancellationToken)
    {
        if (await Context.Services.AnyAsync(x => x.Slug == entity.Slug && x.Id != entity.Id, cancellationToken))
            throw new AlreadyExistsException(ExceptionMessages.DuplicateFound(ObjectName, "Slug", entity.Slug));
    }
}
