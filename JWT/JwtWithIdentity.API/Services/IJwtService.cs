using JwtWithIdentity.API.Entities;

namespace JwtWithIdentity.API.Services
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(AppUser user);
    }
}
