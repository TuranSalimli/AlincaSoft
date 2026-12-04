using AlincaSoftApi.DTOs.ContactUs;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactUssController(IContactUsService _service) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> SendMessage(SendMessageDto dto)
        {
             await _service.SendAsync(dto);
            return Ok("Message sent");
        }
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var message = await _service.GetMessageById(id);
            if (message is null)
                return NotFound("Melumat tapilmadi");
            return Ok(message);
        }
        [HttpGet]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> GetAll()
        {
            var messages = await _service.GetAllMessages();
            return Ok(messages);
        }
    }
}
