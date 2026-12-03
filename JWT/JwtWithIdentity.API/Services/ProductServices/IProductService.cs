using JwtWithIdentity.API.DTOs.ContactInfoDtos;
using JwtWithIdentity.API.DTOs.ProductDtos;

namespace JwtWithIdentity.API.Services.ProductServices
{
    public interface IProductService
    {
        Task<List<ResultProductDto>> GetAllAsync();
        Task<UpdateProductDto> GetByIdAsync(int id);
        Task CreateAsync(CreateProductDto dto);
        Task UpdateAsync(UpdateProductDto dto);
        Task DeleteAsync(int id);
    }
}
