using AlincaSoftApi.SeedData;

namespace AlincaSoftApi.Concretes.InternalService;

public class SeoService(AlincaSoftDbContext context, IFileService fileService, IConfiguration configuration) : ISeoService
{
    private const string Folder = "Seo";

    #region Admin

    public async Task<Response<SeoSettingsGetDTO>> GetAsync(CancellationToken cancellationToken = default)
    {
        var settings = await GetOrCreateSettingsAsync(cancellationToken);
        return Response<SeoSettingsGetDTO>.GetSuccessResponse(await ToDtoAsync(settings, cancellationToken), "SEO ayarları əldə edildi.");
    }

    public async Task<Response<SeoSettingsGetDTO>> UpdateSettingsAsync(
        SeoSettingsPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var settings = await GetOrCreateSettingsAsync(cancellationToken);
        var uploaded = new List<string>();
        var replaced = new List<string>();

        try
        {
            settings.SiteName = putDTO.SiteName.Trim();
            settings.SiteUrl = new Uri(putDTO.SiteUrl.Trim()).GetLeftPart(UriPartial.Authority);
            settings.DefaultTitle.CopyFrom(putDTO.DefaultTitle);
            settings.DefaultDescription.CopyFrom(putDTO.DefaultDescription);
            settings.OgImageAlt.CopyFrom(putDTO.OgImageAlt);

            settings.OgImageUrl = await ReplaceAsync(settings.OgImageUrl, putDTO.OgImage, putDTO.RemoveOgImage, uploaded, replaced);
            settings.FaviconUrl = await ReplaceAsync(settings.FaviconUrl, putDTO.Favicon, putDTO.RemoveFavicon, uploaded, replaced);
            settings.LogoUrl = await ReplaceAsync(settings.LogoUrl, putDTO.Logo, putDTO.RemoveLogo, uploaded, replaced);

            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            foreach (var url in uploaded)
                await fileService.DeleteImageAsync(url);
            throw;
        }

        // Old files are removed only after the database points to the new ones.
        foreach (var url in replaced)
            await fileService.DeleteImageAsync(url);

        return Response<SeoSettingsGetDTO>.GetSuccessResponse(await ToDtoAsync(settings, cancellationToken), "SEO ayarları yeniləndi.");
    }

    public async Task<Response<PageSeoGetDTO>> UpdatePageAsync(
        PageKey page, PageSeoPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(page))
            throw new BadRequestException("Səhifə düzgün deyil.");

        var entity = await context.PageSeos.FirstOrDefaultAsync(x => x.Page == page, cancellationToken);
        if (entity is null)
        {
            entity = new PageSeo { Page = page };
            context.PageSeos.Add(entity);
        }

        entity.MetaTitle.CopyFrom(putDTO.MetaTitle);
        entity.MetaDescription.CopyFrom(putDTO.MetaDescription);
        await context.SaveChangesAsync(cancellationToken);

        return Response<PageSeoGetDTO>.GetSuccessResponse(ToDto(entity), "Səhifənin meta məlumatları yeniləndi.");
    }

    /// <summary>A new file replaces the current one; Remove clears it. Returns the url to store.</summary>
    private async Task<string?> ReplaceAsync(
        string? current, IFormFile? file, bool remove, List<string> uploaded, List<string> replaced)
    {
        if (file is not null)
        {
            var url = await fileService.SaveImageAsync(file, Folder);
            uploaded.Add(url);
            if (!string.IsNullOrWhiteSpace(current)) replaced.Add(current);
            return url;
        }

        if (remove && !string.IsNullOrWhiteSpace(current))
        {
            replaced.Add(current);
            return null;
        }

        return current;
    }

    #endregion

    #region Public

    public async Task<Response<SiteMetaDTO>> GetMetaAsync(string? lang, string? path, CancellationToken cancellationToken = default)
    {
        var meta = SeoBuilder.ResolveMeta(await LoadAsync(cancellationToken), lang, path);
        return Response<SiteMetaDTO>.GetSuccessResponse(meta, "Meta məlumatları əldə edildi.");
    }

    public async Task<string> GetSitemapAsync(CancellationToken cancellationToken = default) =>
        SeoBuilder.Sitemap(await LoadAsync(cancellationToken));

    public async Task<string> GetRobotsAsync(CancellationToken cancellationToken = default) =>
        SeoBuilder.Robots((await LoadAsync(cancellationToken)).Settings);

    private async Task<SeoSnapshot> LoadAsync(CancellationToken cancellationToken)
    {
        var settings = await context.SeoSettings.AsNoTracking().OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(cancellationToken)
                       ?? SeoSeeder.CreateSettings(configuration);

        return new SeoSnapshot(
            settings,
            await context.PageSeos.AsNoTracking().ToListAsync(cancellationToken),
            await context.Services.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).ToListAsync(cancellationToken),
            await context.Products.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt).ToListAsync(cancellationToken),
            await context.Projects.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken),
            await context.ContactInfos.AsNoTracking().OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(cancellationToken));
    }

    #endregion

    private async Task<SeoSettings> GetOrCreateSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await context.SeoSettings.OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(cancellationToken);
        if (settings is not null) return settings;

        settings = SeoSeeder.CreateSettings(configuration);
        context.SeoSettings.Add(settings);
        await context.SaveChangesAsync(cancellationToken);
        return settings;
    }

    private async Task<SeoSettingsGetDTO> ToDtoAsync(SeoSettings settings, CancellationToken cancellationToken)
    {
        var pages = await context.PageSeos.AsNoTracking().ToListAsync(cancellationToken);

        return new SeoSettingsGetDTO
        {
            Id = settings.Id,
            SiteName = settings.SiteName,
            SiteUrl = settings.SiteUrl,
            LogoUrl = settings.LogoUrl,
            OgImageUrl = settings.OgImageUrl,
            FaviconUrl = settings.FaviconUrl,
            DefaultTitle = settings.DefaultTitle,
            DefaultDescription = settings.DefaultDescription,
            OgImageAlt = settings.OgImageAlt,
            // Every page is listed, even if its row does not exist yet.
            Pages = [.. Enum.GetValues<PageKey>().Select(key => ToDto(pages.FirstOrDefault(p => p.Page == key) ?? new PageSeo { Page = key }))]
        };
    }

    private static PageSeoGetDTO ToDto(PageSeo page) =>
        new() { Page = page.Page, MetaTitle = page.MetaTitle, MetaDescription = page.MetaDescription };
}
