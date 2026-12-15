using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AlincaSoftDbContext>();

        if (configuration.GetValue<bool>("Database:AutoMigrate"))
            await context.Database.MigrateAsync();

        var pending = (await context.Database.GetPendingMigrationsAsync()).ToList();
        if (pending.Count > 0)
            throw new InvalidOperationException(
                $"Database is not up to date. Pending migrations: {string.Join(", ", pending)}. " +
                "Run 'dotnet ef database update' or set Database:AutoMigrate to true.");

        await ContactInfoSeeder.SeedAsync(context);
        await UserSeeder.SeedAsync(context, configuration);
        await ContentSeeder.SeedAsync(context);
        await SeoSeeder.SeedAsync(context, configuration);
    }
}
