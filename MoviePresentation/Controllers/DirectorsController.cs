using Microsoft.AspNetCore.Mvc;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DirectorsController : ControllerBase
{
    private readonly IDirectorService _directorService;
    private readonly IMovieService _movieService;

    public DirectorsController(IServiceManager serviceManager)
    {
        _directorService = serviceManager.DirectorService;
        _movieService = serviceManager.MovieService;
    }

    // GET: api/Directors?birthYear=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DirectorDto>>> GetDirector(
        [FromQuery] int? birthYear, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _directorService.GetFilteredAsync(page, pageSize, birthYear);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.Select(a => new DirectorDto()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear,
            Movies = a.Movies.Select(m => MoviesController.MovieToMovieDto(m)).ToList()
        }).ToList();
    }

    // GET: api/Directors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<DirectorDto>> GetDirector(int id)
    {
        Director? director = await _directorService.MustGetAsync(id);

        if (director == null)
        {
            return NotFound();
        }

        return new DirectorDto()
        {
            Id = director.Id,
            Name = director.Name,
            BirthYear = director.BirthYear,
            Movies = [.. director.Movies.Select(m => MoviesController.MovieToMovieDto(m))]
        };
    }

    // PUT: api/Directors/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutDirector(int? id, DirectorUpdateDto director)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Director dir = new()
        {
            Id = (int)id,
            Name = director.Name,
            BirthYear = director.BirthYear
        };

        _directorService.Update(dir);

        await _directorService.CompleteAsync();

        return NoContent();
    }

    // POST: api/Directors
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<DirectorDto>> PostDirector(DirectorCreateDto director)
    {
        Director d = new()
        {
            Name = director.Name,
            BirthYear = director.BirthYear
        };

        _directorService.Add(d);

        await _directorService.CompleteAsync();

        DirectorDto directorDto = new()
        {
            Id = d.Id,
            Name = d.Name,
            BirthYear = d.BirthYear
        };
        return CreatedAtAction("GetDirector", new { id = d.Id }, directorDto);
    }

    // POST: api/movies/{movieId}/directors/{directorId}
    [HttpPost("~/api/movies/{movieId}/directors/{directorId}")]
    public async Task<IActionResult> PostMovieDirector(int? movieId, int? directorId)
    {
        if (movieId == null || directorId == null)
        {
            return BadRequest();
        }

        Movie? movie = await _movieService.MustGetDetailedAsync((int)movieId);

        if (movie == null)
        {
            return NotFound();
        }

        Director? director = await _directorService.MustGetAsync((int)directorId);

        if (director == null)
        {
            return NotFound();
        }

        if (movie.Director == null || movie.Director.Id != directorId)
        {
            movie.Director = director;
        }

        await _directorService.CompleteAsync();

        return NoContent();
    }

    // DELETE: api/Directors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDirector(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Director? director = await _directorService.MustGetAsync((int)id);

        if (director == null)
        {
            return NotFound();
        }

        _directorService.Remove(director);

        await _directorService.CompleteAsync();

        return NoContent();
    }
}
