using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;
using MovieInfrastructure.Data;
using System.Security.Claims;
using System.Text;

namespace MovieInfrastructure
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthenticationService(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task<string> GetJsonWebToken(LoginDto loginInfo)
        {
            var user = await _userManager.FindByNameAsync(loginInfo.Username) ??
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Kan inte hitta användare");

            if (!await _userManager.CheckPasswordAsync(user, loginInfo.Password))
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    "Ogiltiga användaruppgifter");
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName!),
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
            }

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var userClaims = await _userManager.GetClaimsAsync(user);
            claims.AddRange(userClaims);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = creds
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }

        public async Task Register(RegisterDto registrationInfo)
        {
            var user = new ApplicationUser
            {
                UserName = registrationInfo.Username,
                Email = registrationInfo.Email,
                FullName = registrationInfo.FullName,
            };
            var result = await _userManager.CreateAsync(user, registrationInfo.Password);
            if (!result.Succeeded)
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    "Kan inte skapa användare");
            }

            if (await _roleManager.RoleExistsAsync("User"))
            {
                // ...
            }
        }
    }
}
