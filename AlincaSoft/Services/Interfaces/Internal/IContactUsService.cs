using AlincaSoftApi.DTOs.ContactUs;
using AlincaSoftApi.Entities;

namespace AlincaSoftApi.Services.Interfaces.Internal
{
    public interface IContactUsService
    {
        Task SendAsync(SendMessageDto message);
        Task<List<ContactUs>> GetAllMessages();
        Task<ContactUs> GetMessageById(Guid id);
    }
}
