using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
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

    /// <summary>
    /// Hämtar en lista med skådespelare.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/actors?page=...&pageSize=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActorV1(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] PersonFilter filter)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _actorService.GetFiltered(page, pageSize, null, filter);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.ToList();
    }

    /// <summary>
    /// Hämtar en lista med skådespelare.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <param name="orderBy">Sorteringsordning.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/actors?page=...&pageSize=...&name=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<ActorDto>>> GetActorV2(
        [FromQuery] int page, [FromQuery] int pageSize, string? orderBy, [FromQuery] PersonFilter filter)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _actorService.GetFiltered(page, pageSize, orderBy, filter);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(result, page, pageSize, total);
    }

    /// <summary>
    /// Hämtar en skådespelare.
    /// </summary>
    /// <param name="id">Id för skådespelaren.</param>
    /// <response code="200">Skådespelaren har hämtats.</response>
    /// <response code="400">Inget id angavs.</response>
    /// <response code="404">Det finns ingen skådespelare med angivet id.</response>
    // GET: api/actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorWithMoviesDto>> GetActor(int id)
    {
        return await _actorService.Get(id);
    }

    /// <summary>
    /// Uppdaterar en skådespelare.
    /// </summary>
    /// <param name="id">Id för skådespelaren.</param>
    /// <param name="actor">Uppdaterad information om skådespelaren.</param>
    /// <response code="204">Skådespelaren har uppdaterats.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen skådespelare med angivet id.</response>
    // PUT: api/actors/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PutActor(int? id, ActorUpdateDto actor)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _actorService.Update((int)id, actor);

        return NoContent();
    }

    /// <summary>
    /// Lägger till en ny skådespelare.
    /// </summary>
    /// <param name="actor">Information om skådespelaren.</param>
    /// <response code="204">Skådespelaren har skapats.</response>
    /// <response code="400">Felaktig indata.</response>
    // POST: api/actors
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actor)
    {
        ActorDto dto = await _actorService.Add(actor);

        return CreatedAtAction("GetActor", new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Kopplar en skådespelare till en film.
    /// </summary>
    /// <param name="movieId">Id för filmen.</param>
    /// <param name="actorId">Id för skådespelaren.</param>
    /// <response code="204">Skådespelaren har kopplats till filmen.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen film eller skådespelare med de angivna id:na.</response>
    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/actors/{actorId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PostMovieActor(int? movieId, int? actorId)
    {
        if (movieId == null || actorId == null)
        {
            return BadRequest();
        }

        await _actorService.AddMovieActor((int)movieId, (int)actorId);

        return NoContent();
    }

    /// <summary>
    /// Kopplar en skådespelare till en film, med en viss roll.
    /// </summary>
    /// <param name="movieId">Id för filmen.</param>
    /// <param name="movieActor">Innehåller skådespelarens id samt roll.</param>
    /// <response code="204">Skådespelaren har kopplats till filmen.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen film eller skådespelare med de angivna id:na.</response>
    // POST: api/movies/{movieId}/actors
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/actors")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PostMovieActorRole(int? movieId, MovieActorCreateDto movieActor)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        await _actorService.AddMovieActorRole((int)movieId, movieActor);

        return NoContent();
    }

    /// <summary>
    /// Tar bort en skådespelare.
    /// </summary>
    /// <param name="id">Id för skådespelaren.</param>
    /// <response code="204">Skådespelaren har tagits bort.</response>
    /// <response code="400">Inget id angivet.</response>
    /// <response code="404">Det finns ingen skådespelare med angivet id.</response>
    // DELETE: api/actors/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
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
