using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Enums;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.Reservations
{
    public interface IReservationRepository : IGenericRepository<Reservation>
    {
        Task ChangeReservationStatusAsync(int id, ReservationStatus status);
    }
}
