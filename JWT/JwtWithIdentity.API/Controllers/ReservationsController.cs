using JwtWithIdentity.API.DTOs.ReservationDtos;
using JwtWithIdentity.API.Enums;
using JwtWithIdentity.API.Services.ReservationServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReservationsController(IReservationService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ReservationList()
        {
            var reservations = await _service.GetAllAsync();
            return Ok(reservations);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(CreateReservationDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Rezervasyon bilgisi başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateReservationDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok("Rezervasyon bilgisi başarıyla güncellendi.");
        }

        [HttpPut("ChangeStatus/{id}/{status}")]
        public async Task<IActionResult> ChangeStatus(int id, ReservationStatus status)
        {
            await _service.ChangeReservationStatusAsync(id, status);
            return Ok("Rezervasyon durumu güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation = await _service.GetByIdAsync(id);
            if (reservation == null)
            {
                return BadRequest("Rezervasyon bilgisi bulunamadı.");
            }
            return Ok(reservation);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _service.GetByIdAsync(id);
            if (reservation == null)
            {
                return BadRequest("Rezervasyon bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(reservation.Id);
            return NoContent();
        }
    }
}
