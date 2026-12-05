using AutoMapper;
using JwtWithIdentity.API.DTOs.ReservationDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Enums;
using JwtWithIdentity.API.Repositories.Reservations;

namespace JwtWithIdentity.API.Services.ReservationServices
{
    public class ReservationService(IReservationRepository _repository, IMapper _mapper) : IReservationService
    {
        public async Task ChangeReservationStatusAsync(int id, ReservationStatus status)
        {
            await _repository.ChangeReservationStatusAsync(id, status);
        }

        public async Task CreateAsync(CreateReservationDto dto)
        {
            var reservation = _mapper.Map<Reservation>(dto);
            reservation.ReservationStatus = ReservationStatus.Pending;
            await _repository.CreateAsync(reservation);
        }

        public async Task DeleteAsync(int id)
        {
            var reservation = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(reservation);
        }

        public async Task<List<ResultReservationDto>> GetAllAsync()
        {
            var reservation = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultReservationDto>>(reservation);
        }

        public async Task<UpdateReservationDto> GetByIdAsync(int id)
        {
            var reservation = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateReservationDto>(reservation);
        }

        public async Task UpdateAsync(UpdateReservationDto dto)
        {
            var reservation = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, reservation);
            await _repository.UpdateAsync(reservation);

        }
    }
}
