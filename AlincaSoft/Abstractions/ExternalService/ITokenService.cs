using System.Security.Claims;

namespace AlincaSoftApi.Abstractions;

public interface ITokenService
{
    AccessTokenDTO CreateToken(List<Claim> claims);
}
