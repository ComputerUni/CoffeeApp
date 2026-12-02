namespace JwtWithIdentity.Web.DTOs.UserDtos
{
    public class LoginUserDto
    {
        public string UsernameOrEmail { get; set; }
        public string Password { get; set; }
    }
}
