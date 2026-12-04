using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public abstract class SortableCrudService<TEntity, TGetDTO, TPostDTO, TPutDTO>(AlincaSoftDbContext context, IMapper mapper)
    : CrudService<TEntity, TGetDTO, TPostDTO, TPutDTO>(context, mapper)
    where TEntity : SortableEntity, new()
{
    protected sealed override IQueryable<TEntity> Order(IQueryable<TEntity> query) =>
        query.OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt);
}
