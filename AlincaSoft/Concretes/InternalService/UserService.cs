using AlincaSoftApi.Authorization;
using AlincaSoftApi.Mappings;
using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class UserService(AlincaSoftDbContext context, ICurrentUserService currentUserService, IMapper mapper) : IUserService
{
    private const string ObjectName = "İstifadəçi";

    #region Read

    public async Task<Response<List<UserGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await context.Users.AsNoTracking().OrderBy(u => u.CreatedAt).ToListAsync(cancellationToken);
        var users = entities.Select(mapper.ToUserDto).ToList();

        return Response<List<UserGetDTO>>.GetSuccessResponse(users, "İstifadəçilər uğurla əldə edildi.");
    }

    public async Task<Response<UserGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await FindAsync(id, cancellationToken);

        return Response<UserGetDTO>.GetSuccessResponse(mapper.ToUserDto(user), "İstifadəçi uğurla əldə edildi.");
    }

    #endregion

    #region Update

    public async Task<Response<UserGetDTO>> UpdateAsync(Guid id, UserPutDTO putDTO)
    {
        var user = await FindAsync(id);

        // Because nobody can demote or disable themselves, at least one active admin always remains.
        if (IsCurrentUser(id) && (putDTO.Role != Roles.Admin || !putDTO.IsActive))
            throw new BadRequestException("Öz admin hüququnuzu ləğv edə və ya hesabınızı deaktiv edə bilməzsiniz.");

        var roleChanged = user.Role != putDTO.Role;
        var reactivated = !user.IsActive && putDTO.IsActive;
        var accessChanged = roleChanged || !putDTO.IsActive;
        user.FullName = putDTO.FullName.Trim();
        user.Role = putDTO.Role;
        // Hand-picked permissions belonged to the old role.
        if (roleChanged)
            user.CustomPermissions = null;
        user.IsActive = putDTO.IsActive;
        // Deactivation alone keeps the stamp, so the next request answers "account deactivated".
        if (roleChanged || reactivated)
            user.SecurityStamp = Guid.NewGuid().ToString();
        await context.SaveChangesAsync();

        if (accessChanged)
            await RevokeSessionsAsync(id);

        return Response<UserGetDTO>.GetSuccessResponse(mapper.ToUserDto(user), "İstifadəçi uğurla yeniləndi.");
    }

    #endregion

    #region Permissions

    public Response<PermissionsGetDTO> GetPermissions()
    {
        var dto = new PermissionsGetDTO
        {
            Permissions = [.. Permissions.All],
            Roles = [.. Enum.GetValues<Roles>().Select(role => new RoleGetDTO
            {
                Role = role,
                DefaultPermissions = [.. RolePermissions.Defaults(role)],
                CanCustomize = RolePermissions.CanCustomize(role)
            })]
        };

        return Response<PermissionsGetDTO>.GetSuccessResponse(dto, "Rollar və icazələr.");
    }

    public async Task<Response<UserGetDTO>> UpdatePermissionsAsync(Guid id, UserPermissionsPutDTO putDTO)
    {
        var user = await FindAsync(id);

        if (!RolePermissions.CanCustomize(user.Role))
            throw new BadRequestException("Admin və User rollarının icazələri dəyişdirilə bilməz. Əvvəlcə rolu dəyişin.");

        user.CustomPermissions = putDTO.Permissions?.Distinct().ToList();
        // Issued tokens carry the old permissions.
        user.SecurityStamp = Guid.NewGuid().ToString();
        await context.SaveChangesAsync();
        await RevokeSessionsAsync(id);

        return Response<UserGetDTO>.GetSuccessResponse(mapper.ToUserDto(user), "İcazələr yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(Guid id)
    {
        if (IsCurrentUser(id))
            throw new BadRequestException("Öz hesabınızı silə bilməzsiniz.");

        var user = await FindAsync(id);
        user.IsActive = false;
        user.SecurityStamp = Guid.NewGuid().ToString();
        await context.SaveChangesAsync();

        context.Users.Remove(user);
        await context.SaveChangesAsync();
        await RevokeSessionsAsync(id);

        return Response<NoContent>.GetSuccessResponse(null, "İstifadəçi uğurla silindi.");
    }

    #endregion

    private bool IsCurrentUser(Guid id) =>
        Guid.TryParse(currentUserService.UserId, out var currentUserId) && currentUserId == id;

    private async Task<User> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));

    private Task RevokeSessionsAsync(Guid userId) =>
        context.RefreshTokens.Where(t => t.UserId == userId && !t.IsRevoked)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsRevoked, true));
}
