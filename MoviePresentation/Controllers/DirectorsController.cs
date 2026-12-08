using Asp.Versioning;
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

    // GET: api/directors?page=...&pageSize=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<DirectorDto>>> GetDirectorV1(
        [FromQuery] int? birthYear, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _directorService.GetFiltered(page, pageSize, null, birthYear);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.ToList();
    }

    // GET: api/directors?page=...&pageSize=...&name=...&birthYear=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<DirectorDto>>> GetDirectorV2(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? name,
        [FromQuery] int? birthYear)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _directorService.GetFiltered(page, pageSize, name, birthYear);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(result, page, pageSize, total);
    }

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

    // PUT: api/directors/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutDirector(int? id, DirectorUpdateDto director)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _directorService.Update((int)id, director);

        return NoContent();
    }

    // POST: api/directors
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<DirectorDto>> PostDirector(DirectorCreateDto director)
    {
        DirectorDto dto = await _directorService.Add(director);

        return CreatedAtAction("GetDirector", new { id = dto.Id }, dto);
    }

    // POST: api/movies/{movieId}/directors/{directorId}
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/directors/{directorId}")]
    public async Task<IActionResult> PostMovieDirector(int? movieId, int? directorId)
    {
        if (movieId == null || directorId == null)
        {
            return BadRequest();
        }

        await _directorService.AddMovieDirector((int)movieId, (int)directorId);

        return NoContent();
    }

    // DELETE: api/directors/5
    [HttpDelete("{id}")]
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
