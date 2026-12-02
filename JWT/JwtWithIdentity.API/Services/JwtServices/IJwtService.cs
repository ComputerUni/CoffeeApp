using JwtWithIdentity.API.Entities;

namespace JwtWithIdentity.API.Services.JwtServices
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(AppUser user);
    }
}
