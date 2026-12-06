using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.DTOs.SocialMediaDtos;

namespace JwtWithIdentity.API.Services.SocialMediaServices
{
    public interface ISocialMediaService
    {
        Task<List<ResultSocialMediaDto>> GetAllAsync();
        Task<UpdateSocialMediaDto> GetByIdAsync(int id);
        Task CreateAsync(CreateSocialMediaDto dto);
        Task UpdateAsync(UpdateSocialMediaDto dto);
        Task DeleteAsync(int id);
    }
}
