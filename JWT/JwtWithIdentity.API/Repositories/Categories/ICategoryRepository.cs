using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.Categories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> GetCategoriesWithProductsAsync();
    }
}
