using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class CategoryService(AlincaSoftDbContext context, IMapper mapper)
    : CrudService<Category, CategoryGetDTO, CategoryPostDTO, CategoryPutDTO>(context, mapper), ICategoryService
{
    protected override string ObjectName => "Kateqoriya";

    protected override IQueryable<Category> Order(IQueryable<Category> query) => query.OrderBy(x => x.Name);

    protected override async Task EnsureCanSaveAsync(Category entity, CancellationToken cancellationToken)
    {
        if (await Context.Categories.AnyAsync(x => x.Name == entity.Name && x.Id != entity.Id, cancellationToken))
            throw new AlreadyExistsException(ExceptionMessages.DuplicateFound(ObjectName, "Ad", entity.Name));
    }

    protected override async Task EnsureCanDeleteAsync(Category entity, CancellationToken cancellationToken)
    {
        if (await Context.Projects.AnyAsync(x => x.CategoryId == entity.Id, cancellationToken))
            throw new ConflictException("Bu kateqoriyada layihələr var. Əvvəlcə onları silin və ya köçürün.");
    }
}
