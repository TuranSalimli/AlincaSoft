using AlincaSoftApi.Validators;
using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ContactInfoService(AlincaSoftDbContext context, IMapper mapper) : IContactInfoService
{
    public async Task<Response<ContactInfoGetDTO>> GetContactInfoAsync(CancellationToken cancellationToken = default)
    {
        var contactInfo = await context.ContactInfos.AsNoTracking().OrderBy(x => x.CreatedAt)
                              .FirstOrDefaultAsync(cancellationToken)
                          ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound("Əlaqə məlumatları"));

        return Response<ContactInfoGetDTO>.GetSuccessResponse(
            mapper.Map<ContactInfoGetDTO>(contactInfo), "Əlaqə məlumatları uğurla əldə edildi.");
    }

    public async Task<Response<ContactInfoGetDTO>> UpdateContactInfoAsync(
        ContactInfoPutDTO putDTO, CancellationToken cancellationToken = default)
    {
        var contactInfo = await context.ContactInfos.OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(cancellationToken);
        if (contactInfo is null)
        {
            contactInfo = new ContactInfo();
            context.ContactInfos.Add(contactInfo);
        }

        mapper.Map(putDTO, contactInfo);
        contactInfo.PhoneNumber = ValidationRules.NormalizePhone(putDTO.PhoneNumber)!;
        await context.SaveChangesAsync(cancellationToken);

        return Response<ContactInfoGetDTO>.GetSuccessResponse(
            mapper.Map<ContactInfoGetDTO>(contactInfo), "Əlaqə məlumatları uğurla yeniləndi.");
    }
}
