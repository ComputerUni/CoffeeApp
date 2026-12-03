using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.API.Repositories.Products
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetProductsWithCategoriesAsync()
        {
            return await _context.Products.Include(x => x.Category).ToListAsync();
        }
    }
}
