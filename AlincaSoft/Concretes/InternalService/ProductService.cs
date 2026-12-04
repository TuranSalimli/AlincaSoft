using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ProductService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<Product, ProductGetDTO, ProductPostDTO, ProductPutDTO>(context, mapper), IProductService
{
    protected override string ObjectName => "Məhsul";

    protected override async Task EnsureCanSaveAsync(Product entity, CancellationToken cancellationToken)
    {
        if (await Context.Products.AnyAsync(x => x.Slug == entity.Slug && x.Id != entity.Id, cancellationToken))
            throw new AlreadyExistsException(ExceptionMessages.DuplicateFound(ObjectName, "Slug", entity.Slug));
    }
}
