using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DirectorsController : ControllerBase
{
    private readonly MovieContext _context;
    public DirectorsController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Directors?birthYear=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DirectorDto>>> GetDirector(
        [FromQuery] int? birthYear, [FromQuery] int page, [FromQuery] int size)
    {
        IQueryable<Director> result = _context.Director
            .AsNoTracking()
            .Include(d => d.Movies)
            .ThenInclude(m => m.Genres)
            .Include(d => d.Movies)
            .ThenInclude(m => m.Country);

        if (birthYear != null)
        {
            result = result.Where(d => d.BirthYear == birthYear);
        }

        result = result.OrderBy(m => m.Id);

        int total = await result.CountAsync();
        size = size < 1 ? 15 : Math.Min(size, 30);
        page = Math.Clamp(page, 1, 999999);
        if (page > 1)
        {
            result = result.Skip((page - 1) * size);
        }
        result = result.Take(size);
        HttpContext.Response.Headers.Link = MoviesController.GetLinkHeader(page, size, total, Request);

        return await result.Select(a => new DirectorDto()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear,
            Movies = a.Movies.Select(m => MoviesController.MovieToMovieDto(m)).ToList()
        }).ToListAsync();
    }

    // GET: api/Directors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<DirectorDto>> GetDirector(int id)
    {
        Director? director = await _context.Director
            .AsNoTracking()
            .Include(a => a.Movies)
            .ThenInclude(m => m.Genres)
            .Include(a => a.Movies)
            .ThenInclude(m => m.Country)
            .FirstOrDefaultAsync(a => a.Id == id);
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

        Director a = new()
        {
            Id = (int)id,
            Name = director.Name,
            BirthYear = director.BirthYear
        };

        _context.Entry(a).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DirectorExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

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

        _context.Director.Add(d);

        await _context.SaveChangesAsync();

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

        Movie? movie = await _context.Movie.Include(m => m.Director)
            .FirstOrDefaultAsync(m => m.Id == movieId);
        Director? director = await _context.Director.FindAsync(directorId);
        if (movie == null || director == null)
        {
            return NotFound();
        }

        if (movie.Director == null || movie.Director.Id != directorId)
        {
            movie.Director = director;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Directors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDirector(int? id)
    {
        Director? director = await _context.Director
            .Include(d => d.Movies)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (director == null)
        {
            return NotFound();
        }

        _context.Director.Remove(director);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool DirectorExists(int? id)
    {
        return _context.Director.Any(e => e.Id == id);
    }
}
