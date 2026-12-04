namespace AlincaSoftApi.Abstractions;

public interface IContactInfoService
{
    Task<Response<ContactInfoGetDTO>> GetContactInfoAsync(CancellationToken cancellationToken = default);
    Task<Response<ContactInfoGetDTO>> UpdateContactInfoAsync(ContactInfoPutDTO putDTO, CancellationToken cancellationToken = default);
}
