namespace AlincaSoftApi.Authorization;

public static class Policies
{
    public const string AdminOnly = "AdminOnly";

    /// <summary>Anyone who may open the admin panel at all.</summary>
    public const string Staff = "Staff";
}
