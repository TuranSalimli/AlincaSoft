namespace AlincaSoftApi.Authorization;

public static class UserClaims
{
    public const string Id = "sub";
    public const string UserName = "unique_name";
    public const string Email = "email";
    public const string FullName = "name";
    public const string Role = "role";
    public const string Permission = "permission";
    public const string SecurityStamp = "security_stamp";
}
