using AlincaSoftApi.DTOs.ContactInfo;
using AlincaSoftApi.Services.Interfaces.Internal;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlincaSoftApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactInfosController : ControllerBase
    {
        private readonly IContactInfoService _service;

        public ContactInfosController(IContactInfoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _service.GetAsync();

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPut]
        public async Task<IActionResult> Update(ContactInfoUpdateDto dto)
        {
            var data = await _service.UpdateAsync(dto);

            if (data == null)
                return NotFound();

            return Ok(data);
        }
    }
}