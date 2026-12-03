using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.DTOs.ContactInfoDtos;

namespace JwtWithIdentity.API.Services.ContactInfoServices
{
    public interface IContactInfoService
    {
        Task<List<ResultContactInfoDto>> GetAllAsync();
        Task<UpdateContactInfoDto> GetByIdAsync(int id);
        Task CreateAsync(CreateContactInfoDto dto);
        Task UpdateAsync(UpdateContactInfoDto dto);
        Task DeleteAsync(int id);
    }
}
