using AutoMapper;
using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.DTOs.DashboardDtos;
using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.DTOs.ReservationDtos;
using JwtWithIdentity.API.Repositories.Dashboards;

namespace JwtWithIdentity.API.Services.DashboardServices
{
    public class DashboardService(IDashboardRepository _repository, IMapper _mapper) : IDashboardService
    {
        public async Task<ResultDashboardDto> GetDashboardSummaryAsync()
        {
            var lastContacts = await _repository.GetLastContacts();
            var lastProducts = await _repository.GetLastProducts();
            var lastReservations = await _repository.GetLastReservations();

            return new ResultDashboardDto
            {
                TotalCategoryCount = await _repository.GetTotalCategoryCount(),
                TotalProductCount = await _repository.GetTotalProductCount(),
                TotalReservationCount = await _repository.GetTotalReservationCount(),
                TotalContactCount = await _repository.GetTotalContactCount(),
                TotalSubscriberCount = await _repository.GetTotalSubscriberCount(),
                TotalTestimonialCount = await _repository.GetTotalTestimonialCount(),
                AverageProductPrice = await _repository.GetAverageProductPrice(),
                MostExpensiveProductName = await _repository.GetMostExpensiveProductName(),
                CheapestProductName = await _repository.GetCheapestProductName(),
                LastContacts = _mapper.Map<List<ResultContactDto>>(lastContacts),
                LastProducts = _mapper.Map<List<ResultProductDto>>(lastProducts),
                LastReservations = _mapper.Map<List<ResultReservationDto>>(lastReservations)
            };
        }
    }
}
