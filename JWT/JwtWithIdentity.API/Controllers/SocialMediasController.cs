using JwtWithIdentity.API.DTOs.SocialMediaDtos;
using JwtWithIdentity.API.Services.SocialMediaServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SocialMediasController(ISocialMediaService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> SocialMediaList()
        {
            var socialMedias = await _service.GetAllAsync();
            return Ok(socialMedias);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSocialMediaDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Sosyal medya bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateSocialMediaDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Sosyal medya bilgisi başarıyla güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var socialMedia = await _service.GetByIdAsync(id);

            if (socialMedia == null)
            {
                return BadRequest("Sosyal medya bilgisi bulunamadı.");
            }

            return Ok(socialMedia);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var socialMedia = await _service.GetByIdAsync(id);

            if (socialMedia is null)
            {
                return BadRequest("Sosyal medya bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(socialMedia.Id);
            return Ok("Sosyal medya bilgisi başarıyla silindi.");
        }
    }
}
