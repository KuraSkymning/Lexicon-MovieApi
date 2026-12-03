using Microsoft.AspNetCore.Mvc;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ActorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/Actors?birthYear=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActor(
        [FromQuery] int? birthYear, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? 15 : Math.Min(pageSize, 30);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _unitOfWork.Actors.GetFilteredAsync(page, pageSize, birthYear);

        HttpContext.Response.Headers.Link = MoviesController.GetLinkHeader(page, pageSize, total, Request);

        return result.Select(a => new ActorDto()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        }).ToList();
    }

    // GET: api/Actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorWithMoviesDto>> GetActor(int id)
    {
        Actor? actor = await _unitOfWork.Actors.GetDetailedAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        ActorWithMoviesDto a = new ActorWithMoviesDto()
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear,
        };

        foreach (var movie in actor.Movies)
        {
            var ma = await _unitOfWork.MovieActors.GetAsync(movie.Id, actor.Id);
            a.Movies.Add(new MovieWithRoleDto()
            {
                Role = ma?.Role,
                Movie = MoviesController.MovieToMovieDto(movie),
            });
        }

        return a;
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

        Actor? a = await _unitOfWork.Actors.GetAsync((int)id);

        if (a == null)
        {
            return NotFound();
        }

        a.Id = (int)id;
        a.Name = actor.Name;
        a.BirthYear = actor.BirthYear;

        _unitOfWork.Actors.Update(a);

        await _unitOfWork.CompleteAsync();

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

        _unitOfWork.Actors.Add(a);

        await _unitOfWork.CompleteAsync();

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
    public async Task<IActionResult> PostMovieActor(int? movieId, int? actorId)
    {
        if (movieId == null || actorId == null)
        {
            return BadRequest();
        }

        Movie? movie = await _unitOfWork.Movies.GetDetailedAsync((int)movieId);

        if (movie == null)
        {
            return NotFound();
        }

        Actor? actor = await _unitOfWork.Actors.GetAsync((int)actorId);

        if (actor == null)
        {
            return NotFound();
        }

        if (!movie.Actors.Any(a => a.Id == actorId))
        {
            movie.Actors.Add(actor);
        }

        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    // POST: api/movies/{movieId}/actors
    [HttpPost("~/api/movies/{movieId}/actors")]
    public async Task<IActionResult> PostMovieActorRole(int? movieId, MovieActorCreateDto movieActor)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        if (!await _unitOfWork.Movies.AnyAsync((int)movieId))
        {
            return NotFound();
        }

        if (!await _unitOfWork.Actors.AnyAsync(movieActor.ActorId))
        {
            return NotFound();
        }

        MovieActor? ma = await _unitOfWork.MovieActors.GetAsync((int)movieId, movieActor.ActorId);
        if (ma == null)
        {
            ma = new MovieActor()
            {
                MovieId = (int)movieId,
                ActorId = movieActor.ActorId
            };
            _unitOfWork.MovieActors.Add(ma);
        }
        ma.Role = movieActor.Role;

        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    // DELETE: api/Actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Actor? actor = await _unitOfWork.Actors.GetAsync((int)id);

        if (actor == null)
        {
            return NotFound();
        }

        _unitOfWork.Actors.Remove(actor);

        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    private async Task<bool> ActorExists(int? id)
    {
        if (id == null)
        {
            return false;
        }

        return await _unitOfWork.Actors.AnyAsync((int)id);
    }
}
