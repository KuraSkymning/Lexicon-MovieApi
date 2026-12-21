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
public class DirectorsController : ControllerBase
{
    private readonly IDirectorService _directorService;

    public DirectorsController(IServiceManager serviceManager)
    {
        _directorService = serviceManager.DirectorService;
    }

    /// <summary>
    /// Hämtar en lista med regissörer.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/directors?page=...&pageSize=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<DirectorDto>>> GetDirectorV1(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] PersonFilter filter)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _directorService.GetFiltered(page, pageSize, null, filter);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.ToList();
    }

    /// <summary>
    /// Hämtar en lista med regissörer.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <param name="orderBy">Sorteringsordning.</param>
    /// <response code="200">Listan har hämtats.</response>    
    // GET: api/directors?page=...&pageSize=...&name=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<DirectorDto>>> GetDirectorV2(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? orderBy,
        [FromQuery] PersonFilter filter)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _directorService.GetFiltered(page, pageSize, orderBy, filter);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(result, page, pageSize, total);
    }

    /// <summary>
    /// Hämtar en regissör.
    /// </summary>
    /// <param name="id">Id för regissören.</param>
    /// <response code="200">Regissören har hämtats.</response>
    /// <response code="400">Inget id angavs.</response>
    /// <response code="404">Det finns ingen regissör med angivet id.</response>
    // GET: api/directors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<DirectorDto>> GetDirector(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        return await _directorService.Get((int)id);
    }

    /// <summary>
    /// Uppdaterar en regissör.
    /// </summary>
    /// <param name="id">Id för regissören.</param>
    /// <param name="director">Uppdaterad information om regissören.</param>
    /// <response code="204">Regissören har uppdaterats.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen regissör med angivet id.</response>
    // PUT: api/directors/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PutDirector(int? id, DirectorUpdateDto director)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _directorService.Update((int)id, director);

        return NoContent();
    }

    /// <summary>
    /// Lägger till en ny regissör.
    /// </summary>
    /// <param name="director">Information om regissören.</param>
    /// <response code="204">Regissören har skapats.</response>
    /// <response code="400">Felaktig indata.</response>
    // POST: api/directors
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DirectorDto>> PostDirector(DirectorCreateDto director)
    {
        DirectorDto dto = await _directorService.Add(director);

        return CreatedAtAction("GetDirector", new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Kopplar en regissör till en film.
    /// </summary>
    /// <param name="movieId">Id för filmen.</param>
    /// <param name="directorId">Id för regissören.</param>
    /// <response code="204">Regissören har kopplats till filmen.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen film eller regissör med de angivna id:na.</response>
     // POST: api/movies/{movieId}/directors/{directorId}
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/directors/{directorId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PostMovieDirector(int? movieId, int? directorId)
    {
        if (movieId == null || directorId == null)
        {
            return BadRequest();
        }

        await _directorService.AddMovieDirector((int)movieId, (int)directorId);

        return NoContent();
    }

    /// <summary>
    /// Tar bort en regissör.
    /// </summary>
    /// <param name="id">Id för regissören.</param>
    /// <response code="204">Regissören har tagits bort.</response>
    /// <response code="400">Inget id angivet.</response>
    /// <response code="404">Det finns ingen regissör med angivet id.</response>
    // DELETE: api/directors/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDirector(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _directorService.Remove((int)id);

        return NoContent();
    }
}
