using Microsoft.IdentityModel.Tokens;

namespace AlincaSoftApi.Security;

public static class SigningCredentialsHelper
{
    public static SigningCredentials CreateSigningCredentials(SecurityKey securityKey) =>
        new(securityKey, SecurityAlgorithms.HmacSha256);
}
