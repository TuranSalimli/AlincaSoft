namespace AlincaSoftApi.Abstractions;

public interface ISeoService
{
    Task<Response<SeoSettingsGetDTO>> GetAsync(CancellationToken cancellationToken = default);
    Task<Response<SeoSettingsGetDTO>> UpdateSettingsAsync(SeoSettingsPutDTO putDTO, CancellationToken cancellationToken = default);
    Task<Response<PageSeoGetDTO>> UpdatePageAsync(PageKey page, PageSeoPutDTO putDTO, CancellationToken cancellationToken = default);

    Task<Response<SiteMetaDTO>> GetMetaAsync(string? lang, string? path, CancellationToken cancellationToken = default);
    Task<string> GetSitemapAsync(CancellationToken cancellationToken = default);
    Task<string> GetRobotsAsync(CancellationToken cancellationToken = default);
}
