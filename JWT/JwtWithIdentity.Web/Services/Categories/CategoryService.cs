using JwtWithIdentity.Web.DTOs.CategoryDtos;
using System.Net.Http.Headers;

namespace JwtWithIdentity.Web.Services.Categories
{
    public class CategoryService(HttpClient _client) : ICategoryService
    {
        public async Task<List<ResultCategoryDto>> GetAllAsync()
        {
            var response = await _client.GetFromJsonAsync<List<ResultCategoryDto>>("categories");
            return response;
        }
    }
}
