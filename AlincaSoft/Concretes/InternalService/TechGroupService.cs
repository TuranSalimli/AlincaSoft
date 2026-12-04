using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class TechGroupService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<TechGroup, TechGroupGetDTO, TechGroupPostDTO, TechGroupPutDTO>(context, mapper), ITechGroupService
{
    protected override string ObjectName => "Texnologiya qrupu";

    protected override async Task EnsureCanSaveAsync(TechGroup entity, CancellationToken cancellationToken)
    {
        if (await Context.TechGroups.AnyAsync(x => x.Slug == entity.Slug && x.Id != entity.Id, cancellationToken))
            throw new AlreadyExistsException(ExceptionMessages.DuplicateFound(ObjectName, "Slug", entity.Slug));
    }
}
