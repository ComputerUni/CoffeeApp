using JwtWithIdentity.API.DTOs.ContactInfoDtos;
using JwtWithIdentity.API.Services.ContactInfoServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ContactInfosController(IContactInfoService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ContactInfoList()
        {
            var contactInfos = await _service.GetAllAsync();
            return Ok(contactInfos);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateContactInfoDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("İletişim bilgileri başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateContactInfoDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("İletişim bilgileri başarıyla güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contactInfo = await _service.GetByIdAsync(id);

            if (contactInfo == null)
            {
                return BadRequest("İletişim bilgileri bulunamadı.");
            }

            return Ok(contactInfo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var contactInfo = await _service.GetByIdAsync(id);

            if(contactInfo is null)
            {
                return BadRequest("İletişim bilgileri bulunamadı.");
            }

            await _service.DeleteAsync(contactInfo.Id);
            return Ok("İletişim bilgileri başarıyla silindi.");
        }
    }
}
