using JwtWithIdentity.API.DTOs.RoleDtos;
using JwtWithIdentity.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController(RoleManager<AppRole> _roleManager, UserManager<AppUser> _userManager) : ControllerBase
    {

        [HttpPost("assignRole")]
        public async Task<IActionResult> AssignRole(AssignRoleDto model)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if(user == null)
            {
                return BadRequest("Kullanıcı bulunamadı");
            }
            var result = await _userManager.AddToRoleAsync(user, model.RoleName);

            if(!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Kullanıcıya rol başarıyla atandı.");
        }

        [HttpPost("createRole")]
        public async Task<IActionResult> CreateRole(CreateRoleDto model)
        {
            var result = await _roleManager.CreateAsync(new AppRole
            {
                Name = model.Name
            });

            if (!result.Succeeded)
            {
                return BadRequest("Rol sisteme eklenemedi: " + result.Errors);
            }

            return Ok("Rol sisteme başarıyla eklendi.");
        }
    }
}
