using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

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
        [FromQuery] int? birthYear, [FromQuery] int page, [FromQuery] int size)
    {
        IQueryable<Actor> result = _context.Actor
            .AsNoTracking()
            .Include(a => a.Movies)
            .ThenInclude(m => m.Genres)
            .Include(a => a.Movies)
            .ThenInclude(m => m.Country);

        if (birthYear != null)
        {
            result = result.Where(a => a.BirthYear == birthYear);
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

        return await result.Select(a => new ActorDto()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        }).ToListAsync();
    }

    // GET: api/Actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorWithMoviesDto>> GetActor(int id)
    {
        Actor? actor = await _context.Actor
            .AsNoTracking()
            .Include(a => a.Movies)
            .ThenInclude(m => m.Genres)
            .Include(a => a.Movies)
            .ThenInclude(m => m.Country)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (actor == null)
        {
            return NotFound();
        }

        return ActorToActorWithMoviesDto(actor);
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

        Movie? movie = await _context.Movie
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie == null)
        {
            return NotFound();
        }

        Actor? actor = await _context.Actor.FindAsync(actorId);
        if (actor == null)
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

    // POST: api/movies/{movieId}/actors
    [HttpPost("~/api/movies/{movieId}/actors")]
    public async Task<ActionResult<ActorDto>> PostMovieActorRole(int? movieId, MovieActorCreateDto movieActor)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        Movie? movie = await _context.Movie
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie == null)
        {
            return NotFound();
        }

        Actor? actor = await _context.Actor.FindAsync(movieActor.ActorId);
        if (actor == null)
        {
            return NotFound();
        }

        MovieActor? ma = await _context.MovieActor.FindAsync(movieId, movieActor.ActorId);
        if (ma == null)
        {
            ma = new MovieActor()
            {
                MovieId = (int)movieId,
                ActorId = movieActor.ActorId
            };
            _context.MovieActor.Add(ma);
        }
        ma.Role = movieActor.Role;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int? id)
    {
        Actor? actor = await _context.Actor.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        _context.Actor.Remove(actor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private ActorWithMoviesDto ActorToActorWithMoviesDto(Actor actor)
    {
        return new ActorWithMoviesDto()
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear,
            Movies = [.. actor.Movies.Select(m => new MovieWithRoleDto()
            {
                Role = _context.MovieActor.Find(m.Id, actor.Id)?.Role,
                Movie = MoviesController.MovieToMovieDto(m)
            })]
        };
    }

    private bool ActorExists(int? id)
    {
        return _context.Actor.Any(e => e.Id == id);
    }
}
