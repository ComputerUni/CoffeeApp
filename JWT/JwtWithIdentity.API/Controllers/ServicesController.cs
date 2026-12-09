using JwtWithIdentity.API.DTOs.ServiceDtos;
using JwtWithIdentity.API.Services.ServiceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ServicesController(IServiceService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ServiceList()
        {
            var services = await _service.GetAllAsync();
            return Ok(services);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateServiceDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Hizmet bilgisi başarıyla eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateServiceDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Hizmet bilgisi başarıyla güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _service.GetByIdAsync(id);

            if (service is null)
            {
                return BadRequest("Hizmet bilgisi bulunamadı.");
            }

            return Ok(service);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _service.GetByIdAsync(id);

            if (service is null)
            {
                return BadRequest("Himzet bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(service.Id);

            return Ok("Hizmet bilgisi başarıyla silindi.");
        }
    }
}
