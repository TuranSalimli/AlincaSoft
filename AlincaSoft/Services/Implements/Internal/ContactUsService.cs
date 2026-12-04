using AlincaSoftApi.Context;
using AlincaSoftApi.DTOs.ContactUs;
using AlincaSoftApi.Entities;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.EntityFrameworkCore;

namespace AlincaSoftApi.Services.Implements.Internal
{
    public class ContactUsService : IContactUsService
    {
        private readonly AlincaSoftDbContext _context;
        public ContactUsService(AlincaSoftDbContext context)
        {
            _context = context; 
        }

        public async Task<List<ContactUs>> GetAllMessages()
        {
            return await _context.ContactUss.AsNoTracking()
                .ToListAsync();
        }

        public async Task<ContactUs> GetMessageById(Guid id)
        {
            return await _context.ContactUss.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task SendAsync(SendMessageDto message)
        {
            var contactUs = new ContactUs
            { Name = message.Name,
            Email = message.Email,
            PhoneNumber = message.PhoneNumber,
            Message = message.Message
            };
            await _context.ContactUss.AddAsync(contactUs);
            await _context.SaveChangesAsync();
        }
    }
}
