using JwtWithIdentity.API.DTOs.AboutDtos;
using JwtWithIdentity.API.DTOs.CategoryDtos;

namespace JwtWithIdentity.API.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllAsync();
        Task<UpdateCategoryDto> GetByIdAsync(int id);
        Task CreateAsync(CreateCategoryDto dto);
        Task UpdateAsync(UpdateCategoryDto dto);
        Task DeleteAsync(int id);
        Task<List<CategoryWithProductsDto>> GetAllWithProductsAsync();
    }
}
