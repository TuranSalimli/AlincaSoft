namespace AlincaSoftApi.Abstractions;

public interface ISiteService
{
    Task<Response<List<SiteServiceDTO>>> GetServicesAsync(string? lang, CancellationToken cancellationToken = default);
    Task<Response<List<SiteProductDTO>>> GetProductsAsync(string? lang, CancellationToken cancellationToken = default);
    Task<Response<List<SitePartnerDTO>>> GetPartnersAsync(string? lang, CancellationToken cancellationToken = default);
    Task<Response<SiteAboutDTO>> GetAboutAsync(string? lang, CancellationToken cancellationToken = default);
    Task<Response<SiteContentDTO>> GetContentAsync(string? lang, CancellationToken cancellationToken = default);
}
