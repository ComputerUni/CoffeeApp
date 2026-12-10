using JwtWithIdentity.API.Entities;

namespace JwtWithIdentity.API.Repositories.Dashboards
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalCategoryCount();
        Task<int> GetTotalProductCount();
        Task<int> GetTotalReservationCount();
        Task<int> GetTotalContactCount();
        Task<int> GetTotalSubscriberCount();
        Task<int> GetTotalTestimonialCount();
        Task<decimal> GetAverageProductPrice();
        Task<string> GetMostExpensiveProductName();
        Task<string> GetCheapestProductName();
        Task<List<Reservation>> GetLastReservations();
        Task<List<Contact>> GetLastContacts();
        Task<List<Product>> GetLastProducts();
    }
}
