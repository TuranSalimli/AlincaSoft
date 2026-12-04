using AlincaSoftApi.Concretes.ExternalService;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData;

public static class UserSeeder
{
    public static async Task SeedAsync(AlincaSoftDbContext context, IConfiguration configuration)
    {
        if (await context.Users.AnyAsync(x => x.Role == Roles.Admin && x.IsActive))
            return;

        var settings = configuration.GetSection("AdminSettings");
        var userName = settings["UserName"]?.Trim();
        var fullName = settings["FullName"]?.Trim();
        var email = settings["Email"]?.Trim().ToLowerInvariant();
        var password = settings["Password"];

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Admin settings are not configured correctly.");

        // Never silently promote or overwrite an existing account.
        if (await context.Users.IgnoreQueryFilters().AnyAsync(x => x.Email == email || x.UserName == userName))
            return;

        context.Users.Add(new User
        {
            UserName = userName,
            FullName = fullName,
            Email = email,
            PasswordHash = new Hasher().Hash(password),
            Role = Roles.Admin
        });
        await context.SaveChangesAsync();
    }
}
