using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Models;
using MovieApi.Data;
using MovieApi.DTOs;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly MovieContext _context;
    public ActorsController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Actors?birthYear=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActor(
        [FromQuery] int? birthYear)
    {
        var result = _context.Actor.AsQueryable();

        if (birthYear != null)
        {
            result = result.Where(a => a.BirthYear == birthYear);
        }

        return await result.Select(a => new ActorDto()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear,
            Movies = a.Movies.Select(m => new MovieDto()
            {
                Id = m.Id,
                Title = m.Title,
                Duration = m.Duration,
                Genres = m.Genres.Select(g => g.GenreName).ToList(),
                Year = m.Year
            }).ToList()
        }).ToListAsync();
    }

    // GET: api/Actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        Actor? actor = await _context.Actor
            .Include(a => a.Movies)
            .ThenInclude(m => m.Genres)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (actor == null)
        {
            return NotFound();
        }

        return new ActorDto()
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear,
            Movies = actor.Movies.Select(m => new MovieDto()
            {
                Id = m.Id,
                Title = m.Title,
                Duration = m.Duration,
                Genres = m.Genres.Select(g => g.GenreName).ToList(),
                Year = m.Year
            }).ToList()
        };
    }

    // PUT: api/Actors/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int? id, ActorUpdateDto actor)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Actor a = new()
        {
            Id = (int)id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        _context.Entry(a).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ActorExists(id))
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

    // POST: api/Actors
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actor)
    {
        Actor a = new()
        {
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        _context.Actor.Add(a);
        await _context.SaveChangesAsync();

        ActorDto actorDto = new()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        };
        return CreatedAtAction("GetActor", new { id = a.Id }, actorDto);
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
    public async Task<ActionResult<ActorDto>> PostMovieActor(int? movieId, int? actorId)
    {
        if (movieId == null || actorId == null)
        {
            return BadRequest();
        }

        Movie? movie = await _context.Movie.Include(m => m.Actors).AsAsyncEnumerable()
            .FirstOrDefaultAsync(m => m.Id == movieId);
        Actor? actor = await _context.Actor.FindAsync(actorId);
        if (movie == null || actor == null)
        {
            return NotFound();
        }

        if (!movie.Actors.Any(a => a.Id == actorId))
        {
            movie.Actors.Add(actor);
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int? id)
    {
        var actor = await _context.Actor.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        _context.Actor.Remove(actor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ActorExists(int? id)
    {
        return _context.Actor.Any(e => e.Id == id);
    }
}
