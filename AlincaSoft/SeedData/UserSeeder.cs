using AlincaSoftApi.Context;
using AlincaSoftApi.Entities;
using AlincaSoftApi.Enums;
using AlincaSoftApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData
{
    public static  class UserSeeder
    {
        public static async Task SeedAsync(
       IServiceProvider serviceProvider,
       IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AlincaSoftDbContext>();

            var adminSettings = configuration.GetSection("AdminSettings");

            var userName = adminSettings["UserName"];
            var fullName = adminSettings["FullName"];
            var email = adminSettings["Email"]?.Trim().ToLowerInvariant();
            var password = adminSettings["Password"];

            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Admin settings are not configured correctly.");
            }

            var adminExists = await context.Users
                .AnyAsync(x => x.Email == email || x.UserName == userName);

            if (adminExists)
                return;

            var admin = new User
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                FullName = fullName,
                Email = email,
                PasswordHash = PasswordHelper.HashPassword(password),
                Role = Roles.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();
        }
    }
}
