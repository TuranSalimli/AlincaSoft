using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class PartnerService(AlincaSoftDbContext context, IFileService fileService, IMapper mapper) : IPartnerService
{
    private const string Folder = "PartnerLogos";
    private const string ObjectName = "Partnyor";

    #region Read

    public async Task<Response<List<PartnerGetDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await context.Partners.AsNoTracking().OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
        var partners = mapper.Map<List<PartnerGetDTO>>(entities);

        return Response<List<PartnerGetDTO>>.GetSuccessResponse(partners, "Partnyorlar uğurla əldə edildi.");
    }

    public async Task<Response<PartnerGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var partner = await GetDtoAsync(id, cancellationToken);

        return Response<PartnerGetDTO>.GetSuccessResponse(partner, "Partnyor uğurla əldə edildi.");
    }

    #endregion

    #region Create

    public async Task<Response<PartnerGetDTO>> CreateAsync(PartnerPostDTO postDTO, CancellationToken cancellationToken = default)
    {
        var logo = postDTO.Logo ?? throw new BadRequestException("Loqo mütləq əlavə edilməlidir.");
        var logoUrl = await fileService.SaveImageAsync(logo, Folder);

        Partner partner;
        try
        {
            partner = new Partner
            {
                Name = postDTO.Name.Trim(),
                Website = NormalizeWebsite(postDTO.Website),
                SortOrder = postDTO.SortOrder,
                IsActive = postDTO.IsActive,
                LogoUrl = logoUrl
            };
            partner.LogoAlt.CopyFrom(postDTO.LogoAlt);

            context.Partners.Add(partner);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await fileService.DeleteImageAsync(logoUrl);
            throw;
        }

        var partnerGetDTO = await GetDtoAsync(partner.Id, cancellationToken);

        return Response<PartnerGetDTO>.GetSuccessResponse(partnerGetDTO, "Partnyor uğurla yaradıldı.", 201);
    }

    #endregion

    #region Update

    public async Task<Response<PartnerGetDTO>> UpdateAsync(
        Guid id, PartnerPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var partner = await FindAsync(id, cancellationToken);
        string? newLogoUrl = null;
        string? replacedLogoUrl = null;

        try
        {
            partner.Name = putDTO.Name.Trim();
            partner.Website = NormalizeWebsite(putDTO.Website);
            partner.SortOrder = putDTO.SortOrder;
            partner.IsActive = putDTO.IsActive;
            partner.LogoAlt.CopyFrom(putDTO.LogoAlt);

            if (putDTO.Logo is not null)
            {
                replacedLogoUrl = partner.LogoUrl;
                newLogoUrl = await fileService.SaveImageAsync(putDTO.Logo, Folder);
                partner.LogoUrl = newLogoUrl;
            }

            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (newLogoUrl is not null)
                await fileService.DeleteImageAsync(newLogoUrl);
            throw;
        }

        // The old logo is removed only after the database points to the new one.
        if (!string.IsNullOrWhiteSpace(replacedLogoUrl))
            await fileService.DeleteImageAsync(replacedLogoUrl);

        var partnerGetDTO = await GetDtoAsync(id, cancellationToken);

        return Response<PartnerGetDTO>.GetSuccessResponse(partnerGetDTO, "Partnyor uğurla yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var partner = await FindAsync(id, cancellationToken);
        var logoUrl = partner.LogoUrl;

        context.Partners.Remove(partner);
        await context.SaveChangesAsync(cancellationToken);

        await fileService.DeleteImageAsync(logoUrl);

        return Response<NoContent>.GetSuccessResponse(null, "Partnyor uğurla silindi.");
    }

    #endregion

    private async Task<Partner> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await context.Partners.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));

    private async Task<PartnerGetDTO> GetDtoAsync(Guid id, CancellationToken cancellationToken) =>
        mapper.Map<PartnerGetDTO>(
            await context.Partners.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName)));

    private static string? NormalizeWebsite(string? website) =>
        string.IsNullOrWhiteSpace(website) ? null : website.Trim();
}
