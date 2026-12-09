using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.Services.BannerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class BannersController(IBannerService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> BannerList()
        {
            var banners = await _service.GetAllAsync();
            return Ok(banners);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBannerDto dto)
        {
            await _service.CreateAsync(dto);
            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateBannerDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Banner kaydı başarıyla güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var banner = await _service.GetByIdAsync(id);

            if(banner is null)
            {
                return BadRequest("Banner kaydı bulunamadı.");
            }

            return Ok(banner);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _service.GetByIdAsync(id);

            if(banner is null)
            {
                return BadRequest("Banner kaydı bulunamadı.");
            }

            await _service.DeleteAsync(banner.Id);

            return Ok("Banner kaydı başarıyla silindi.");
        } 
    }
}
