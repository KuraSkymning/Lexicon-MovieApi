using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IAuthenticationService
    {
        Task<string> GetJsonWebToken(LoginDto loginInfo);
        Task Register(RegisterDto registrationInfo);
    }
}
