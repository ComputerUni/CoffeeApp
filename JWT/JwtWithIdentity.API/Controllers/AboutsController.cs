using JwtWithIdentity.API.DTOs.AboutDtos;
using JwtWithIdentity.API.Services.AboutServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AboutsController(IAboutService _aboutService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> AboutList()
        {
            var abouts = await _aboutService.GetAllAsync();
            return Ok(abouts);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutDto dto)
        {
            await _aboutService.CreateAsync(dto);
            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAboutDto dto)
        {
            await _aboutService.UpdateAsync(dto);
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var about = await _aboutService.GetByIdAsync(id);
            if (about == null)
            {
                return BadRequest("Hakkımda Bilgisi Bulunamadı.");
            }
            return Ok(about);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var about = await _aboutService.GetByIdAsync(id);
            if (about == null)
            {
                return BadRequest("Hakkımda Bilgisi Bulunamadı.");
            }

            await _aboutService.DeleteAsync(about.Id);
            return NoContent();
        }

    }
}
