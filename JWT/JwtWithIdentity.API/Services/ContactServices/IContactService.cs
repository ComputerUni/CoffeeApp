using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.DTOs.ContactDtos;

namespace JwtWithIdentity.API.Services.ContactServices
{
    public interface IContactService
    {
        Task<List<ResultContactDto>> GetAllAsync();
        Task<UpdateContactDto> GetByIdAsync(int id);
        Task CreateAsync(CreateContactDto dto);
        Task UpdateAsync(UpdateContactDto dto);
        Task DeleteAsync(int id);
        Task ReplyAsync(ReplyContactDto dto);
    }
}
