using JwtWithIdentity.API.DTOs.ServiceDtos;

namespace JwtWithIdentity.API.Services.ServiceServices
{
    public interface IServiceService
    {
        Task<List<ResultServiceDto>> GetAllAsync();
        Task<UpdateServiceDto> GetByIdAsync(int id);
        Task CreateAsync(CreateServiceDto dto);
        Task UpdateAsync(UpdateServiceDto dto);
        Task DeleteAsync(int id);
    }
}
