using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;

namespace MoviePresentation.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registrationInfo)
        {
            await _authService.Register(registrationInfo);

            return Ok();
        }

        /// <summary>
        /// Loggar in.
        /// </summary>
        /// <response code="200">Inloggningen lyckades.</response>
        /// <response code="401">Inloggningen misslyckades på grund av ogiltiga användaruppgifter.</response>
        // GET: api/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginInfo)
        {
            string token = await _authService.GetJsonWebToken(loginInfo);

            return Ok(new { Token = token });
        }
    }
}