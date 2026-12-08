using AutoMapper;
using JwtWithIdentity.API.DTOs.ReservationDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Enums;
using JwtWithIdentity.API.Helpers;
using JwtWithIdentity.API.Repositories.Reservations;
using JwtWithIdentity.API.Services.MailServices;

namespace JwtWithIdentity.API.Services.ReservationServices
{
    public class ReservationService(IReservationRepository _repository, IMapper _mapper, IMailService _service) : IReservationService
    {
        public async Task ChangeReservationStatusAsync(int id, ReservationStatus status)
        {
            var reservation = await _repository.GetByIdAsync(id);
            if (reservation is null) return;

            await _repository.ChangeReservationStatusAsync(id, status);

            if(status == ReservationStatus.Approved)
            {
                var body = EmailTemplates.ReservationApproved(reservation.Name, reservation.ReservationDate, reservation.ReservationTime, reservation.PersonCount, reservation.Message);
                await _service.SendEmailAsync(reservation.Email, "KOPPEE - Rezervasyonunuz Onaylandı", body);
            }
            else if(status == ReservationStatus.Cancelled)
            {
                var body = EmailTemplates.ReservationCancelled(reservation.Name, reservation.ReservationDate, reservation.ReservationTime);
                await _service.SendEmailAsync(reservation.Email, "KOPPEE - Rezervasyon Bilgilendirmesi", body);
            }
        }

        public async Task CreateAsync(CreateReservationDto dto)
        {
            var reservation = _mapper.Map<Reservation>(dto);
            reservation.ReservationStatus = ReservationStatus.Pending;
            await _repository.CreateAsync(reservation);
            var body = EmailTemplates.ReservationReceived(reservation.Name, reservation.ReservationDate, reservation.ReservationTime, reservation.PersonCount, reservation.Message);
            await _service.SendEmailAsync(reservation.Email, "KOPPEE - Rezervasyon Talebiniz Alındı", body);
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
