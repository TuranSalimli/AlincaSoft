using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class UserService(AlincaSoftDbContext context, ICurrentUserService currentUserService, IMapper mapper) : IUserService
{
    private const string ObjectName = "İstifadəçi";

    #region Read

    public async Task<Response<List<UserGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await mapper.ProjectTo<UserGetDTO>(context.Users.AsNoTracking().OrderBy(u => u.CreatedAt))
            .ToListAsync(cancellationToken);

        return Response<List<UserGetDTO>>.GetSuccessResponse(users, "İstifadəçilər uğurla əldə edildi.");
    }

    public async Task<Response<UserGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await FindAsync(id, cancellationToken);

        return Response<UserGetDTO>.GetSuccessResponse(mapper.Map<UserGetDTO>(user), "İstifadəçi uğurla əldə edildi.");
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
        user.IsActive = putDTO.IsActive;
        // Deactivation alone keeps the stamp, so the next request answers "account deactivated".
        if (roleChanged || reactivated)
            user.SecurityStamp = Guid.NewGuid().ToString();
        await context.SaveChangesAsync();

        if (accessChanged)
            await RevokeSessionsAsync(id);

        return Response<UserGetDTO>.GetSuccessResponse(mapper.Map<UserGetDTO>(user), "İstifadəçi uğurla yeniləndi.");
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
