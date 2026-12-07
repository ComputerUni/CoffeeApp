using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.DTOs.CategoryDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Services.CategoryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController(ICategoryService _service) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _service.GetAllAsync();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto category)
        {
            await _service.CreateAsync(category);
            return Ok("Kategori başarıyla oluşturuldu.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDto category)
        {
            await _service.UpdateAsync(category);
            return Ok("Kategori başarıyla güncellendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _service.GetByIdAsync(id);

            if (category == null)
            {
                return BadRequest("Kategori Bulunamadı");
            }

            return Ok(category);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _service.GetByIdAsync(id);

            if (category == null)
            {
                return BadRequest("Kategori Bulunamadı.");
            }

            await _service.DeleteAsync(category.Id);

            return Ok("Kategori başarıyla silindi.");
        }

        [AllowAnonymous]
        [HttpGet("with-products")]
        public async Task<IActionResult> GetWithProducts()
        {
            var categories = await _service.GetAllWithProductsAsync();
            return Ok(categories);
        }


    }
}
