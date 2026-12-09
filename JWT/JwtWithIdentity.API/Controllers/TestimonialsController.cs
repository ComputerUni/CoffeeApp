using JwtWithIdentity.API.DTOs.TestimonialDtos;
using JwtWithIdentity.API.Services.TestimonialServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TestimonialsController(ITestimonialService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> TestimonialList()
        {
            var testimonials = await _service.GetAllAsync();
            return Ok(testimonials);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTestimonialDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Referans bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateTestimonialDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Referans bilgisi başarıyla güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var testimonial = await _service.GetByIdAsync(id);
            if (testimonial == null)
            {
                return BadRequest("Referans bilgisi bulunamadı.");
            }
            return Ok(testimonial);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var testimonial = await _service.GetByIdAsync(id);
            if (testimonial == null)
            {
                return BadRequest("Referans bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(testimonial.Id);
            return NoContent();
        }
    }
}
