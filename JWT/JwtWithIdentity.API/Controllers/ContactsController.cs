using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.Services.ContactServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ContactsController(IContactService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ContactList()
        {
            var contacts = await _service.GetAllAsync();
            return Ok(contacts);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(CreateContactDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("İletişim bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateContactDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("İletişim bilgisi başarıyla güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contact = await _service.GetByIdAsync(id);

            if(contact == null)
            {
                return BadRequest("İletişim bilgisi bulunamadı.");
            }

            return Ok(contact);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _service.GetByIdAsync(id);

            if (contact == null)
            {
                return BadRequest("İletişim bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(contact.Id);

            return Ok("İletişim bilgisi başarıyla silindi.");
        }

        [HttpPost("reply")]
        public async Task<IActionResult> Reply(ReplyContactDto dto)
        {
            await _service.ReplyAsync(dto);
            return Ok("Yanıtınız başarıyla gönderildi.");
        }
    }
}
