using System.Security.Claims;
using System.Security.Cryptography;
using AlincaSoftApi.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AlincaSoftApi.Concretes.ExternalService;

public class JWTService(IOptions<TokenOptions> options) : ITokenService
{
    private readonly TokenOptions _tokenOptions = options.Value;

    public AccessTokenDTO CreateToken(List<Claim> claims)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_tokenOptions.AccessTokenMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _tokenOptions.Issuer,
            Audience = _tokenOptions.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            Expires = expiresAt,
            SigningCredentials = SigningCredentialsHelper.CreateSigningCredentials(
                SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecretKey))
        };

        return new AccessTokenDTO
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            ExpiredAt = expiresAt,
            RefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            RefreshTokenExpiredAt = now.AddDays(_tokenOptions.RefreshTokenDays)
        };
    }
}
