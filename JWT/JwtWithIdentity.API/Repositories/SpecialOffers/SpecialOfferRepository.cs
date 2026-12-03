using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.SpecialOffers
{
    public class SpecialOfferRepository : GenericRepository<SpecialOffer>, ISpecialOfferRepository
    {
        public SpecialOfferRepository(AppDbContext context) : base(context)
        {
        }
    }
}
