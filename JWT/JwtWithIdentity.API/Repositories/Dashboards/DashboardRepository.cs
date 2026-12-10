using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.API.Repositories.Dashboards
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetAverageProductPrice()
        {
            return await _context.Products.AnyAsync()
                ? await _context.Products.AverageAsync(x => x.Price)
                : 0;
        }

        public async Task<string> GetCheapestProductName()
        {
            return await _context.Products.OrderBy(x => x.Price).Select(x => x.Name).FirstOrDefaultAsync();
        }

        public async Task<List<Contact>> GetLastContacts()
        {
            return await _context.Contacts.OrderByDescending(x => x.Id).Take(5).ToListAsync();
        }

        public async Task<List<Product>> GetLastProducts()
        {
            return await _context.Products.OrderByDescending(x => x.Id).Take(5).ToListAsync();
        }

        public async Task<List<Reservation>> GetLastReservations()
        {
            return await _context.Reservations.OrderByDescending(x => x.Id).Take(5).ToListAsync();
        }

        public async Task<string> GetMostExpensiveProductName()
        {
            return await _context.Products.OrderByDescending(x => x.Price).Select(x => x.Name).FirstOrDefaultAsync();
        }

        public async Task<int> GetTotalCategoryCount()
        {
            return await _context.Categories.CountAsync();
        }

        public async Task<int> GetTotalContactCount()
        {
            return await _context.Contacts.CountAsync();
        }

        public async Task<int> GetTotalProductCount()
        {
            return await _context.Products.CountAsync();
        }

        public async Task<int> GetTotalReservationCount()
        {
            return await _context.Reservations.CountAsync();
        }

        public async Task<int> GetTotalSubscriberCount()
        {
            return await _context.Subscribers.CountAsync();
        }

        public async Task<int> GetTotalTestimonialCount()
        {
            return await _context.Testimonials.CountAsync();
        }
    }
}
