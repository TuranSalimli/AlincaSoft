namespace AlincaSoftApi.Abstractions;

public interface ICrudService<TGetDTO, in TPostDTO, in TPutDTO>
{
    #region Read
    Task<Response<List<TGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Response<TGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    #endregion

    #region Create
    Task<Response<TGetDTO>> CreateAsync(TPostDTO postDTO, CancellationToken cancellationToken = default);
    #endregion

    #region Update
    Task<Response<TGetDTO>> UpdateAsync(Guid id, TPutDTO putDTO, CancellationToken cancellationToken = default);
    #endregion

    #region Delete
    Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    #endregion
}
