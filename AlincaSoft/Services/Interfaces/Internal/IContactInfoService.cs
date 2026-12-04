using AlincaSoftApi.DTOs.ContactInfo;

namespace AlincaSoftApi.Services.Interfaces.Internal
{
    public interface IContactInfoService
    {
        Task<ContactInfoGetDto?> GetAsync();
        Task<ContactInfoGetDto?> UpdateAsync(ContactInfoUpdateDto dto);
    }
}
