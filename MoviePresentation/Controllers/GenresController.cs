using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.ServiceContracts;
namespace MovieApi.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[ApiController]
public class GenresController : ControllerBase
{
    private readonly IMovieService _movieService;

    public GenresController(IServiceManager serviceManager)
    {
        _movieService = serviceManager.MovieService;
    }

    /// <summary>
    /// Hämtar en lista över alla genrer.
    /// </summary>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/genres
    [HttpGet]
    public async Task<ActionResult<IEnumerable<string>>> GetGenre()
    {
        return (await _movieService.GetGenres()).ToList();
    }
}
