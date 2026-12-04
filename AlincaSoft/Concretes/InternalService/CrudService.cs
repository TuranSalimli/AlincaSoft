using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

/// <summary>Shared create/read/update/soft-delete logic for simple entities.</summary>
public abstract class CrudService<TEntity, TGetDTO, TPostDTO, TPutDTO>(AlincaSoftDbContext context, IMapper mapper)
    : ICrudService<TGetDTO, TPostDTO, TPutDTO>
    where TEntity : AuditableEntity, new()
{
    protected AlincaSoftDbContext Context { get; } = context;
    protected IMapper Mapper { get; } = mapper;

    /// <summary>Name used in response messages.</summary>
    protected abstract string ObjectName { get; }

    #region Read

    public async Task<Response<List<TGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await Order(Context.Set<TEntity>().AsNoTracking()).ToListAsync(cancellationToken);

        return Response<List<TGetDTO>>.GetSuccessResponse(
            Mapper.Map<List<TGetDTO>>(entities), "Məlumatlar uğurla əldə edildi.");
    }

    public async Task<Response<TGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(id, cancellationToken);

        return Response<TGetDTO>.GetSuccessResponse(Mapper.Map<TGetDTO>(entity), $"{ObjectName} uğurla əldə edildi.");
    }

    #endregion

    #region Create

    public async Task<Response<TGetDTO>> CreateAsync(TPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var entity = new TEntity();
        Mapper.Map(postDTO, entity);
        await EnsureCanSaveAsync(entity, cancellationToken);

        Context.Add(entity);
        await Context.SaveChangesAsync(cancellationToken);

        return Response<TGetDTO>.GetSuccessResponse(Mapper.Map<TGetDTO>(entity), $"{ObjectName} uğurla yaradıldı.", 201);
    }

    #endregion

    #region Update

    public async Task<Response<TGetDTO>> UpdateAsync(Guid id, TPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(id, cancellationToken);
        Mapper.Map(putDTO, entity);
        await EnsureCanSaveAsync(entity, cancellationToken);

        await Context.SaveChangesAsync(cancellationToken);

        return Response<TGetDTO>.GetSuccessResponse(Mapper.Map<TGetDTO>(entity), $"{ObjectName} uğurla yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(id, cancellationToken);
        await EnsureCanDeleteAsync(entity, cancellationToken);

        Context.Remove(entity); // soft delete, see AuditableEntitySaveChangesInterceptor
        await Context.SaveChangesAsync(cancellationToken);

        return Response<NoContent>.GetSuccessResponse(null, $"{ObjectName} uğurla silindi.");
    }

    #endregion

    protected abstract IQueryable<TEntity> Order(IQueryable<TEntity> query);

    protected virtual Task EnsureCanSaveAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    protected virtual Task EnsureCanDeleteAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task<TEntity> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await Context.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));
}
