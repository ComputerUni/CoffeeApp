using JwtWithIdentity.Web.DTOs.UserDtos;
using JwtWithIdentity.Web.Services.Users;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.Web.Controllers
{
    public class AuthController(IUserService _userService) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginUserDto loginUserDto)
        {
            var result = await _userService.LoginAsync(loginUserDto);

            if(!result)
            {
                ModelState.AddModelError("", "Email / Kullanıcı Adı veya Şifre Hatalı");
                return View(loginUserDto);
            }

            return RedirectToAction("Index", "Category");
        }
    }
}
