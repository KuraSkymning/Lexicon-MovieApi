using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MovieApi.DTOs;
using MovieCore.Models;
using System.Security.Claims;
using System.Text;

namespace MoviePresentation.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName,
            };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            if (await _roleManager.RoleExistsAsync("User"))
            {
                // ...
            }

            return Ok();
        }

        /// <summary>
        /// Loggar in.
        /// </summary>
        /// <response code="200">Inloggningen lyckades.</response>
        /// <response code="401">Inloggningen misslyckades på grund av ogiltiga användaruppgifter.</response>
        // GET: api/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto model)
        {
            // För enkelhetens skull kör vi en hårdkodad kontroll (ersätt med databas)
            if (model.Username != "admin" || model.Password != "hemligt")
            {
                return Unauthorized("Ogiltiga användaruppgifter.");
            }

            var claims = new List<Claim>
            {
                new (ClaimTypes.Name, model.Username),
                new (ClaimTypes.Role, "Admin")
            };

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

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return Ok(new { Token = token });
        }
    }
}