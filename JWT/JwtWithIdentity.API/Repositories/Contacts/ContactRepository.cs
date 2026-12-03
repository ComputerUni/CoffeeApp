using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.Contacts
{
    public class ContactRepository : GenericRepository<Contact>, IContactRepository
    {
        public ContactRepository(AppDbContext context) : base(context)
        {
        }
    }
}
