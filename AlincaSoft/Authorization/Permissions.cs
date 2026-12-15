namespace AlincaSoftApi.Authorization;

/// <summary>One permission per admin panel section.</summary>
public static class Permissions
{
    public const string Dashboard    = "dashboard";
    public const string Messages     = "messages";
    public const string Projects     = "projects";
    public const string Services     = "services";
    public const string Technologies = "technologies";
    public const string Content      = "content";
    public const string Partners     = "partners";
    public const string Blogs        = "blogs";
    public const string Seo          = "seo";

    // User management is deliberately not a permission: it stays with the Admin role,
    // otherwise whoever held it could give themselves every other permission.
    public static readonly string[] All =
    [
        Dashboard, Messages, Projects, Services, Technologies, Content, Partners, Blogs, Seo
    ];
}
