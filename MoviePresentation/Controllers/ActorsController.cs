using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IActorService _actorService;

    public ActorsController(IServiceManager serviceManager)
    {
        _actorService = serviceManager.ActorService;
    }

    // GET: api/actors?birthYear=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActorV1(
        [FromQuery] int? birthYear, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _actorService.GetFiltered(page, pageSize, null, birthYear);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.ToList();
    }

    // GET: api/actors?page=...&pageSize=...&name=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<ActorDto>>> GetActorV2(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? name,
        [FromQuery] int? birthYear)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _actorService.GetFiltered(page, pageSize, name, birthYear);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(result, page, pageSize, total);
    }

    // GET: api/actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorWithMoviesDto>> GetActor(int id)
    {
        return await _actorService.Get(id);
    }

    // PUT: api/actors/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int? id, ActorUpdateDto actor)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _actorService.Update((int)id, actor);

        return NoContent();
    }

    // POST: api/actors
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actor)
    {
        ActorDto dto = await _actorService.Add(actor);

        return CreatedAtAction("GetActor", new { id = dto.Id }, dto);
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> PostMovieActor(int? movieId, int? actorId)
    {
        if (movieId == null || actorId == null)
        {
            return BadRequest();
        }

        await _actorService.AddMovieActor((int)movieId, (int)actorId);

        return NoContent();
    }

    // POST: api/movies/{movieId}/actors
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/actors")]
    public async Task<IActionResult> PostMovieActorRole(int? movieId, MovieActorCreateDto movieActor)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        await _actorService.AddMovieActorRole((int)movieId, movieActor);

        return NoContent();
    }

    // DELETE: api/actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _actorService.Remove((int)id);

        return NoContent();
    }
}
