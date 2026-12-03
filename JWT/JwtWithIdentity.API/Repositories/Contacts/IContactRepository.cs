using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.Contacts
{
    public interface IContactRepository : IGenericRepository<Contact>
    {
    }
}
