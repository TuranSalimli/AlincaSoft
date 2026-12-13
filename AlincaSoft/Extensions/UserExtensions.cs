using System.Security.Claims;
using AlincaSoftApi.Authorization;

namespace AlincaSoftApi.Extensions;

public static class UserExtensions
{
    public static List<Claim> GetUserClaims(this User user) =>
    [
        new(UserClaims.Id, user.Id.ToString()),
        new(UserClaims.UserName, user.UserName),
        new(UserClaims.Email, user.Email),
        new(UserClaims.FullName, user.FullName),
        new(UserClaims.Role, user.Role.ToString()),
        new(UserClaims.SecurityStamp, user.SecurityStamp),
        .. RolePermissions.Resolve(user.Role, user.CustomPermissions)
            .Select(permission => new Claim(UserClaims.Permission, permission))
    ];
}
