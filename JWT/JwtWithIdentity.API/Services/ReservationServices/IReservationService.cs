using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.DTOs.ReservationDtos;
using JwtWithIdentity.API.Enums;

namespace JwtWithIdentity.API.Services.ReservationServices
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllAsync();
        Task<UpdateReservationDto> GetByIdAsync(int id);
        Task CreateAsync(CreateReservationDto dto);
        Task UpdateAsync(UpdateReservationDto dto);
        Task DeleteAsync(int id);
        Task ChangeReservationStatusAsync(int id, ReservationStatus status);

    }
}
