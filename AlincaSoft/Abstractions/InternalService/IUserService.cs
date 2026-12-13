namespace AlincaSoftApi.Abstractions;

public interface IUserService
{
    Task<Response<List<UserGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Response<UserGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Response<UserGetDTO>> UpdateAsync(Guid id, UserPutDTO putDTO);
    Task<Response<NoContent>> DeleteAsync(Guid id);
    Response<PermissionsGetDTO> GetPermissions();
    Task<Response<UserGetDTO>> UpdatePermissionsAsync(Guid id, UserPermissionsPutDTO putDTO);
}
