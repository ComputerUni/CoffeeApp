using JwtWithIdentity.API.DTOs.SubscriberDtos;

namespace JwtWithIdentity.API.Services.SubscriberServices
{
    public interface ISubscriberService
    {
        Task<List<ResultSubscriberDto>> GetAllAsync();
        Task<ResultSubscriberDto> GetByIdAsync(int id);
        Task CreateAsync(CreateSubscriberDto dto);
        Task DeleteAsync(int id);
    }
}
