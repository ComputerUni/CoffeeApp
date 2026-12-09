using JwtWithIdentity.API.DTOs.SubscriberDtos;
using JwtWithIdentity.API.Services.SubscriberServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SubscribersController(ISubscriberService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> SubscriberList()
        {
            var subscribers = await _service.GetAllAsync();
            return Ok(subscribers);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(CreateSubscriberDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("Bülten aboneliği başarıyla oluşturuldu.");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var subscriber = await _service.GetByIdAsync(id);
            if (subscriber == null)
            {
                return BadRequest("Bülten aboneliği bulunamadı.");
            }
            return Ok(subscriber);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var subscriber = await _service.GetByIdAsync(id);
            if (subscriber == null)
            {
                return BadRequest("Bülten aboneliği bilgisi bulunamadı.");
            }

            await _service.DeleteAsync(subscriber.Id);
            return NoContent();
        }
    }
}
