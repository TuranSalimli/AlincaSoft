using AlincaSoftApi.Context;
using AlincaSoftApi.DTOs.ContactInfo;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Services.Implements.Internal
{
    public class ContactInfoService : IContactInfoService
    {
        private readonly AlincaSoftDbContext _context;
        public ContactInfoService(AlincaSoftDbContext context)
        {
            _context = context;
        }
        public async Task<ContactInfoGetDto?> GetAsync()
        {
            var data = await _context.ContactInfos.FirstOrDefaultAsync(x=>!x.IsDeleted);
            if (data is null) return null;

            return new ContactInfoGetDto
            {
                Id = data.Id,
                PhoneNumber = data.PhoneNumber,
                Email = data.Email,
                Address = data.Address,
                Instagram = data.Instagram,
                Facebook = data.Facebook,
                LinkedIn = data.LinkedIn,
                YouTube = data.YouTube
            };

        }

        public async Task<ContactInfoGetDto?> UpdateAsync(ContactInfoUpdateDto dto)
        {
            var data = await _context.ContactInfos.FirstOrDefaultAsync(x=>!x.IsDeleted);
            if (data is null) return null;
            data.PhoneNumber = dto.PhoneNumber;
            data.Email = dto.Email;
            data.Address = dto.Address;
            data.Instagram = dto.Instagram;
            data.Facebook = dto.Facebook;
            data.LinkedIn = dto.LinkedIn;
            data.YouTube = dto.YouTube;

            await _context.SaveChangesAsync();


            return new ContactInfoGetDto
            {
                Id = data.Id,
                PhoneNumber = data.PhoneNumber,
                Email = data.Email,
                Address = data.Address,
                Instagram = data.Instagram,
                Facebook = data.Facebook,
                LinkedIn = data.LinkedIn,
                YouTube = data.YouTube
            };
        }
    }
}
