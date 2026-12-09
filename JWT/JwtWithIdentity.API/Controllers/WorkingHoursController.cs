using JwtWithIdentity.API.DTOs.WorkingHourDtos;
using JwtWithIdentity.API.Services.WorkingHourServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class WorkingHoursController(IWorkingHourService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> WorkingHourList()
        {
            var workingHours = await _service.GetAllAsync();
            return Ok(workingHours);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateWorkingHourDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Çalışma saatleri bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateWorkingHourDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Çalışma saatleri bilgisi başarıyla güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var workingHour = await _service.GetByIdAsync(id);

            if (workingHour == null)
            {
                return BadRequest("Çalışma saatleri bilgisi bulunamadı.");
            }

            return Ok(workingHour);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var workingHour = await _service.GetByIdAsync(id);

            if (workingHour is null)
            {
                return BadRequest("Çalışma saatleri bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(workingHour.Id);
            return Ok("Çalışma saatleri bilgisi başarıyla silindi.");
        }
    }
}
