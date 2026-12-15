namespace AlincaSoftApi.Concretes.InternalService;

public class SiteService(AlincaSoftDbContext context) : ISiteService
{
    private const string SuccessMessage = "Məlumatlar uğurla əldə edildi.";

    public async Task<Response<List<SiteServiceDTO>>> GetServicesAsync(string? lang, CancellationToken cancellationToken = default)
    {
        var items = await Published(context.Services).ToListAsync(cancellationToken);

        var services = items.Select((x, index) => new SiteServiceDTO(
            x.Slug, Number(index), x.Icon, x.Tag.Get(lang), x.Title.Get(lang), x.Text.Get(lang), x.Points.Get(lang))).ToList();

        return Response<List<SiteServiceDTO>>.GetSuccessResponse(services, SuccessMessage);
    }

    public async Task<Response<List<SiteProductDTO>>> GetProductsAsync(string? lang, CancellationToken cancellationToken = default)
    {
        var items = await Published(context.Products).ToListAsync(cancellationToken);

        var products = items.Select(x => new SiteProductDTO(
            x.Slug, x.Kind, x.Name, x.Tag.Get(lang), x.Status.ToString().ToLowerInvariant(),
            x.Accent, x.Text.Get(lang), x.Features.Get(lang))).ToList();

        return Response<List<SiteProductDTO>>.GetSuccessResponse(products, SuccessMessage);
    }

    public async Task<Response<List<SitePartnerDTO>>> GetPartnersAsync(string? lang, CancellationToken cancellationToken = default)
    {
        var items = await Published(context.Partners).ToListAsync(cancellationToken);

        var partners = items.Select(x => new SitePartnerDTO(x.Name, x.LogoUrl, x.Website, x.LogoAlt.Get(lang))).ToList();

        return Response<List<SitePartnerDTO>>.GetSuccessResponse(partners, SuccessMessage);
    }

    public async Task<Response<SiteAboutDTO>> GetAboutAsync(string? lang, CancellationToken cancellationToken = default)
    {
        var paragraphs = await Published(context.ContentBlocks)
            .Where(x => x.Section == ContentSection.AboutParagraph).ToListAsync(cancellationToken);
        var stats = await Published(context.Stats).ToListAsync(cancellationToken);

        var about = new SiteAboutDTO(
            paragraphs.Select(x => x.Text.Get(lang)).ToList(),
            stats.Select(x => new SiteStatDTO(x.Value, x.Suffix, x.Label.Get(lang))).ToList());

        return Response<SiteAboutDTO>.GetSuccessResponse(about, SuccessMessage);
    }

    public async Task<Response<SiteContentDTO>> GetContentAsync(string? lang, CancellationToken cancellationToken = default)
    {
        var blocks = await Published(context.ContentBlocks).ToListAsync(cancellationToken);
        var tech = await Published(context.TechGroups).ToListAsync(cancellationToken);

        List<SiteTitledTextDTO> Titled(ContentSection section) => blocks
            .Where(x => x.Section == section)
            .Select(x => new SiteTitledTextDTO(x.Title.Get(lang), x.Text.Get(lang)))
            .ToList();

        var content = new SiteContentDTO(
            Titled(ContentSection.Value),
            Titled(ContentSection.ProcessStep),
            blocks.Where(x => x.Section == ContentSection.MissionArm)
                .Select((x, index) => new SiteMissionArmDTO(
                    Number(index), x.Icon, x.Title.Get(lang), x.Subtitle.Get(lang), x.Text.Get(lang)))
                .ToList(),
            tech.Select(x => new SiteTechGroupDTO(x.Slug, x.Label.Get(lang), x.Items)).ToList());

        return Response<SiteContentDTO>.GetSuccessResponse(content, SuccessMessage);
    }

    private static IQueryable<T> Published<T>(DbSet<T> set) where T : SortableEntity =>
        set.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt);

    private static string Number(int index) => (index + 1).ToString("00");
}
