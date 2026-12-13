using System.Security.Cryptography;
using System.Text;
using AlincaSoftApi.Extensions;
using AlincaSoftApi.Mappings;
using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class AccountService(
    AlincaSoftDbContext context,
    IHasher hasher,
    ITokenService tokenService,
    ICurrentUserService currentUserService,
    IMapper mapper) : IAccountService
{
    private const string ObjectName = "İstifadəçi";

    // Verified when the user does not exist, so response time does not reveal which accounts exist.
    private static string? _dummyHash;

    #region SignUp

    public async Task<Response<Guid>> SignUpAsync(SignUpDTO signUpDTO)
    {
        var userName = signUpDTO.UserName.Trim();
        var email = signUpDTO.Email.Trim().ToLowerInvariant();

        // Soft-deleted users still occupy the unique indexes.
        if (await context.Users.IgnoreQueryFilters().AnyAsync(u => u.UserName == userName || u.Email == email))
            throw new AlreadyExistsException("İstifadəçi adı və ya e-poçt artıq istifadə olunur.");

        var user = new User
        {
            UserName = userName,
            FullName = signUpDTO.FullName.Trim(),
            Email = email,
            PasswordHash = hasher.Hash(signUpDTO.Password),
            Role = signUpDTO.Role
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Response<Guid>.GetSuccessResponse(user.Id, "İstifadəçi yaradıldı.", 201);
    }

    #endregion

    #region SignIn

    public async Task<Response<SignInResponseDTO>> SignInAsync(SignInDTO signInDTO)
    {
        var login = signInDTO.UserNameOrEmail.Trim();
        var email = login.ToLowerInvariant();
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == login || u.Email == email);

        var passwordMatches = hasher.VerifyHashedData(
            signInDTO.Password, user?.PasswordHash ?? (_dummyHash ??= hasher.Hash(Guid.NewGuid().ToString())));

        if (user is null || !user.IsActive || !passwordMatches)
            throw new InvalidUserCredentialsException();

        await context.RefreshTokens.IgnoreQueryFilters()
            .Where(t => t.UserId == user.Id && t.ExpiresAt <= DateTime.UtcNow)
            .ExecuteDeleteAsync();

        return await CreateSignInResponseAsync(user);
    }

    public async Task<Response<SignInResponseDTO>> SignInWithRefreshTokenAsync(string refreshToken)
    {
        const string invalidToken = "Refresh token etibarsızdır və ya vaxtı bitib.";

        var hash = HashToken(refreshToken);
        var token = await context.RefreshTokens.AsNoTracking().Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == hash);

        if (token is null || token.ExpiresAt <= DateTime.UtcNow || !token.User.IsActive)
            throw new InvalidUserCredentialsException(invalidToken);

        // Atomic: of two concurrent requests with the same token only one can revoke it.
        var revoked = await context.RefreshTokens
            .Where(t => t.Id == token.Id && !t.IsRevoked)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsRevoked, true));

        if (revoked == 0)
        {
            // A revoked token was replayed: treat it as stolen and end every session of the user.
            await RevokeAllAsync(token.UserId);
            throw new InvalidUserCredentialsException(invalidToken);
        }

        return await CreateSignInResponseAsync(token.User);
    }

    #endregion

    #region Logout

    public async Task<Response<NoContent>> LogoutAsync(string refreshToken)
    {
        var hash = HashToken(refreshToken);
        await context.RefreshTokens.Where(t => t.Token == hash)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsRevoked, true));

        return Response<NoContent>.GetSuccessResponse(null, "Sistemdən çıxış edildi.");
    }

    #endregion

    #region ChangePassword

    public async Task<Response<NoContent>> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO)
    {
        var userId = CurrentUserId();
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId)
                   ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));

        if (!hasher.VerifyHashedData(changePasswordDTO.CurrentPassword, user.PasswordHash))
            throw new BadRequestException("Hazırkı şifrə yanlışdır.");

        user.PasswordHash = hasher.Hash(changePasswordDTO.NewPassword);
        user.SecurityStamp = Guid.NewGuid().ToString();
        await context.SaveChangesAsync();
        await RevokeAllAsync(userId);

        return Response<NoContent>.GetSuccessResponse(null, "Şifrə dəyişdirildi. Yenidən daxil olun.");
    }

    #endregion

    #region MyInformation

    public async Task<Response<UserGetDTO>> GetMyInformationAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUserId();
        var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                   ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));

        return Response<UserGetDTO>.GetSuccessResponse(mapper.ToUserDto(user), "Məlumatlarınız.");
    }

    #endregion

    private Guid CurrentUserId() =>
        Guid.TryParse(currentUserService.UserId, out var id)
            ? id
            : throw new InvalidUserCredentialsException("Sistemə giriş tələb olunur.");

    private Task RevokeAllAsync(Guid userId) =>
        context.RefreshTokens.Where(t => t.UserId == userId && !t.IsRevoked)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsRevoked, true));

    private async Task<Response<SignInResponseDTO>> CreateSignInResponseAsync(User user)
    {
        var accessToken = tokenService.CreateToken(user.GetUserClaims());

        context.RefreshTokens.Add(new RefreshToken
        {
            Token = HashToken(accessToken.RefreshToken),
            UserId = user.Id,
            ExpiresAt = accessToken.RefreshTokenExpiredAt
        });
        await context.SaveChangesAsync();

        var response = new SignInResponseDTO
        {
            Name = user.FullName,
            AccessToken = accessToken.Token,
            AccessTokenExpireAt = accessToken.ExpiredAt,
            RefreshToken = accessToken.RefreshToken,
            RefreshTokenExpireAt = accessToken.RefreshTokenExpiredAt
        };

        return Response<SignInResponseDTO>.GetSuccessResponse(response, "Sistemə uğurla daxil oldunuz.");
    }

    private static string HashToken(string token) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
