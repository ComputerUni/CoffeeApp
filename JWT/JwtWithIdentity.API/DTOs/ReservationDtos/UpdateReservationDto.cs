using JwtWithIdentity.API.Enums;

namespace JwtWithIdentity.API.DTOs.ReservationDtos
{
    public class UpdateReservationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Message { get; set; }
        public DateTime ReservationDate { get; set; }
        public string ReservationTime { get; set; }
        public int PersonCount { get; set; }
        public ReservationStatus ReservationStatus { get; set; }
    }
}
