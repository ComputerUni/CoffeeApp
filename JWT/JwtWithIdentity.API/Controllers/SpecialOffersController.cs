using JwtWithIdentity.API.DTOs.SpecialOfferDtos;
using JwtWithIdentity.API.Services.SpecialOfferServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SpecialOffersController(ISpecialOfferService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> SpecialOfferList()
        {
            var specialOffers = await _service.GetAllAsync();
            return Ok(specialOffers);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSpecialOfferDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Özel teklif bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateSpecialOfferDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Özel teklif bilgisi başarıyla güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var specialOffer = await _service.GetByIdAsync(id);
            if (specialOffer == null)
            {
                return BadRequest("Özel teklif bilgisi bulunamadı.");
            }
            return Ok(specialOffer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var specialOffer = await _service.GetByIdAsync(id);
            if (specialOffer == null)
            {
                return BadRequest("Özel teklif bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(specialOffer.Id);
            return NoContent();
        }
    }
}
