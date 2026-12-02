using JwtWithIdentity.Web.DTOs.UserDtos;

namespace JwtWithIdentity.Web.Services.Users
{
    public interface IUserService
    {
        Task<bool> LoginAsync(LoginUserDto loginUserDto);
    }
}
