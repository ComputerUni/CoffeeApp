using JwtWithIdentity.API.DTOs.SpecialOfferDtos;

namespace JwtWithIdentity.API.Services.SpecialOfferServices
{
    public interface ISpecialOfferService
    {
        Task<List<ResultSpecialOfferDto>> GetAllAsync();
        Task<UpdateSpecialOfferDto> GetByIdAsync(int id);
        Task CreateAsync(CreateSpecialOfferDto dto);
        Task UpdateAsync(UpdateSpecialOfferDto dto);
        Task DeleteAsync(int id);
    }
}
