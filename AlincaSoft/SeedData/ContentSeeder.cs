using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.SeedData;

/// <summary>
/// Loads the landing page's initial texts into empty tables only. Soft-deleted rows count as data,
/// so content removed by an admin does not come back after a restart.
/// </summary>
public static class ContentSeeder
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private sealed record SeedContent(
        List<Service> Services,
        List<Product> Products,
        List<Stat> Stats,
        List<ContentBlock> ContentBlocks,
        List<TechGroup> TechGroups);

    public static async Task SeedAsync(AlincaSoftDbContext context)
    {
        await using var stream = typeof(ContentSeeder).Assembly
            .GetManifestResourceStream("AlincaSoftApi.SeedData.site-content.json")
            ?? throw new InvalidOperationException("Embedded seed file site-content.json was not found.");

        var content = await JsonSerializer.DeserializeAsync<SeedContent>(stream, Options)
                      ?? throw new InvalidOperationException("Seed file is empty.");

        await AddIfEmptyAsync(context, content.Services);
        await AddIfEmptyAsync(context, content.Products);
        await AddIfEmptyAsync(context, content.Stats);
        await AddIfEmptyAsync(context, content.ContentBlocks);
        await AddIfEmptyAsync(context, content.TechGroups);
        await context.SaveChangesAsync();
    }

    private static async Task AddIfEmptyAsync<T>(AlincaSoftDbContext context, List<T> items) where T : AuditableEntity
    {
        if (!await context.Set<T>().IgnoreQueryFilters().AnyAsync())
            context.Set<T>().AddRange(items);
    }
}
