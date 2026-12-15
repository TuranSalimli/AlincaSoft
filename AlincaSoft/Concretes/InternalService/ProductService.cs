using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ProductService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<Product, ProductGetDTO, ProductPostDTO, ProductPutDTO>(context, mapper), IProductService
{
    protected override string ObjectName => "Məhsul";

    protected override async Task EnsureCanSaveAsync(Product entity, CancellationToken cancellationToken)
    {
        entity.Slug = await SlugHelper.ResolveAsync(
            entity.Slug, [entity.Name], "product", ObjectName,
            slug => Context.Products.AnyAsync(x => x.Slug == slug && x.Id != entity.Id, cancellationToken));
    }
}
