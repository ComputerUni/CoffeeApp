using JwtWithIdentity.API.DTOs.BannerDtos;

namespace JwtWithIdentity.API.Services.BannerServices
{
    public interface IBannerService
    {
        Task<List<ResultBannerDto>> GetAllAsync();
        Task<UpdateBannerDto> GetByIdAsync(int id);
        Task CreateAsync(CreateBannerDto dto);
        Task UpdateAsync(UpdateBannerDto dto);
        Task DeleteAsync(int id);
    }
}
