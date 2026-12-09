using JwtWithIdentity.API.DTOs.OfferDtos;
using JwtWithIdentity.API.Services.OfferServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OffersController(IOfferService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> OfferList()
        {
            var offers = await _service.GetAllAsync();
            return Ok(offers);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOfferDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Kampanya bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateOfferDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Kampanya bilgisi başarıyla güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var offer = await _service.GetByIdAsync(id);

            if (offer == null)
            {
                return BadRequest("Kampanya bilgisi bulunamadı.");
            }

            return Ok(offer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var offer = await _service.GetByIdAsync(id);

            if (offer is null)
            {
                return BadRequest("Kampanya bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(offer.Id);
            return Ok("Kampanya bilgisi başarıyla silindi.");
        }
    }
}
