using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.DTOs.OfferDtos;

namespace JwtWithIdentity.API.Services.OfferServices
{
    public interface IOfferService
    {
        Task<List<ResultOfferDto>> GetAllAsync();
        Task<UpdateOfferDto> GetByIdAsync(int id);
        Task CreateAsync(CreateOfferDto dto);
        Task UpdateAsync(UpdateOfferDto dto);
        Task DeleteAsync(int id);
    }
}
