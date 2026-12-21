using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MoviePresentation.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Authorize]
    public class SecureDataController : ControllerBase
    {
        /// <summary>
        /// Hämta hemlig data.
        /// </summary>
        /// <response code="200">Hämtningen lyckades.</response>
        /// <response code="401">Hämtningen misslyckades på grund av saknad behörighet.</response>
        // GET: api/SecureData
        [HttpGet]
        public IActionResult GetSecureData()
        {
            var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            return Ok(new { Message = $"Grattis {userName}, du har nått en skyddad endpoint!" });
        }
    }
}
