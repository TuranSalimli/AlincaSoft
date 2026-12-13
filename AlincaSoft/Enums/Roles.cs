namespace AlincaSoftApi.Enums;

/// <summary>Stored in the database as a number: never renumber an existing role.</summary>
public enum Roles
{
    /// <summary>Management and system administrators: everything, including users.</summary>
    Admin = 1,
    /// <summary>Marketing: the texts, news and partners of the website.</summary>
    ContentManager = 2,
    /// <summary>No access to the admin panel.</summary>
    User = 4,
    /// <summary>Portfolio and incoming project applications.</summary>
    ProjectManager = 8,
    /// <summary>Sales and business development: incoming messages and partners.</summary>
    Sales = 16,
    /// <summary>Technical content: technology stack and blog.</summary>
    Developer = 32
}
