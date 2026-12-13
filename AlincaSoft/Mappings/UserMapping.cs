using AlincaSoftApi.Authorization;
using AutoMapper;

namespace AlincaSoftApi.Mappings;

public static class UserMapping
{
    // Permissions are computed in memory: the role defaults cannot be translated to SQL.
    public static UserGetDTO ToUserDto(this IMapper mapper, User user)
    {
        var dto = mapper.Map<UserGetDTO>(user);
        dto.Permissions = RolePermissions.Resolve(user.Role, user.CustomPermissions);
        dto.HasCustomPermissions = user.CustomPermissions is not null;
        return dto;
    }
}
