using JwtWithIdentity.Web.DTOs.CategoryDtos;

namespace JwtWithIdentity.Web.Services.Categories
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllAsync();
    }
}
