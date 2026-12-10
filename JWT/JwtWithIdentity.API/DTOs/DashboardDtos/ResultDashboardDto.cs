using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.DTOs.ReservationDtos;

namespace JwtWithIdentity.API.DTOs.DashboardDtos
{
    public class ResultDashboardDto
    {
        public int TotalCategoryCount { get; set; }
        public int TotalProductCount { get; set; }
        public int TotalReservationCount { get; set; }
        public int TotalContactCount { get; set; }
        public int TotalSubscriberCount { get; set; }
        public int TotalTestimonialCount { get; set; }
        public decimal AverageProductPrice { get; set; }
        public string MostExpensiveProductName { get; set; }
        public string CheapestProductName { get; set; }
        public List<ResultReservationDto> LastReservations { get; set; }
        public List<ResultContactDto> LastContacts { get; set; }
        public List<ResultProductDto> LastProducts { get; set; }

    }
}
