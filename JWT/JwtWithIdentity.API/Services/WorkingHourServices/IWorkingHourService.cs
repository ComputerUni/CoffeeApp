using JwtWithIdentity.API.DTOs.SocialMediaDtos;
using JwtWithIdentity.API.DTOs.WorkingHourDtos;

namespace JwtWithIdentity.API.Services.WorkingHourServices
{
    public interface IWorkingHourService
    {
        Task<List<ResultWorkingHourDto>> GetAllAsync();
        Task<UpdateWorkingHourDto> GetByIdAsync(int id);
        Task CreateAsync(CreateWorkingHourDto dto);
        Task UpdateAsync(UpdateWorkingHourDto dto);
        Task DeleteAsync(int id);
    }
}
