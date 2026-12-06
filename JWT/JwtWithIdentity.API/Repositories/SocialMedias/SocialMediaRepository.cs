using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.SocialMedias
{
    public class SocialMediaRepository : GenericRepository<SocialMedia>, ISocialMediaRepository
    {
        public SocialMediaRepository(AppDbContext context) : base(context)
        {
        }
    }
}
