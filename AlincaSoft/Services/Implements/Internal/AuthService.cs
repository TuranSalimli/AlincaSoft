using AlincaSoftApi.Context;
using AlincaSoftApi.DTOs.Auth;
using AlincaSoftApi.Entities;
using AlincaSoftApi.Helpers;
using AlincaSoftApi.Services.Implements.External;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Services.Implements.Internal;

public class AuthService(AlincaSoftDbContext context, JwtTokenService tokenService, IConfiguration configuration) : IAuthService
{
    public async Task<string?> RegisterAsync(RegisterDto dto)
    {
        var normalizedUserName = dto.UserName.Trim();
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var userExists = await context.Users.AnyAsync(user =>
            user.UserName == normalizedUserName || user.Email == normalizedEmail);

        if (userExists)
            return "Username or email is already in use.";

        await context.Users.AddAsync(new User
        {
            UserName = normalizedUserName,
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = PasswordHelper.HashPassword(dto.Password)
        });
        await context.SaveChangesAsync();
        return null;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var login = dto.UserNameOrEmail.Trim();
        var normalizedEmail = login.ToLowerInvariant();
        var user = await context.Users.FirstOrDefaultAsync(candidate =>
            candidate.UserName == login || candidate.Email == normalizedEmail);

        if (user is null || !user.IsActive || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
            return null;

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> RefreshAsync(string refreshToken)
    {
        var token = await context.RefreshTokens.Include(item => item.User)
            .FirstOrDefaultAsync(item => item.Token == refreshToken && !item.IsDeleted);

        if (token is null || token.IsRevoked || token.ExpiresAt <= DateTime.UtcNow || !token.User.IsActive)
            return null;

        token.IsRevoked = true;
        return await CreateAuthResponseAsync(token.User);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var token = await context.RefreshTokens.FirstOrDefaultAsync(item => item.Token == refreshToken && !item.IsDeleted);
        if (token is null || token.IsRevoked)
            return;

        token.IsRevoked = true;
        await context.SaveChangesAsync();
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(User user)
    {
        var (accessToken, accessTokenExpiresAt) = tokenService.CreateAccessToken(user);
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(configuration.GetValue<int?>("Jwt:RefreshTokenDays") ?? 7);
        var refreshToken = tokenService.CreateRefreshToken();
        await context.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = refreshTokenExpiresAt
        });
        await context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpireDate = accessTokenExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpireDate = refreshTokenExpiresAt
        };
    }
}
