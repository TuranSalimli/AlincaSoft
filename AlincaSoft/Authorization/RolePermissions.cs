namespace AlincaSoftApi.Authorization;

/// <summary>What each role can do unless an admin has set the user's permissions by hand.</summary>
public static class RolePermissions
{
    public static IReadOnlyList<string> Defaults(Roles role) => role switch
    {
        Roles.Admin => Permissions.All,
        Roles.ProjectManager => [Permissions.Dashboard, Permissions.Messages, Permissions.Projects],
        Roles.Sales => [Permissions.Dashboard, Permissions.Messages, Permissions.Partners],
        Roles.ContentManager =>
            [Permissions.Dashboard, Permissions.Content, Permissions.Services, Permissions.Partners, Permissions.Blogs, Permissions.Seo],
        Roles.Developer => [Permissions.Dashboard, Permissions.Technologies, Permissions.Blogs],
        _ => []
    };

    /// <summary>The permissions a user actually has. Admin and User cannot be customized.</summary>
    public static List<string> Resolve(Roles role, IEnumerable<string>? custom) =>
        custom is null || !CanCustomize(role)
            ? [.. Defaults(role)]
            : [.. Permissions.All.Intersect(custom)];

    public static bool CanCustomize(Roles role) => role is not (Roles.Admin or Roles.User);
}
