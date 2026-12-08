using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public static int DefaultPageSize => 10;

    public static int MaxPageSize => 100;

    public MoviesController(IServiceManager serviceManager)
    {
        _movieService = serviceManager.MovieService;
    }

    // GET: api/movies?genre=...&year=...&country=...&director=...&actor=...&language=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovieV1(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? genre,
        [FromQuery] int? year, [FromQuery] string? country, [FromQuery] string? director,
        [FromQuery] string? actor, [FromQuery] string? language)
    {
        pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (movies, total) = await _movieService.GetFiltered(
            page, pageSize, null, genre, year, country, director, actor, language);

        HttpContext.Response.Headers.Link = GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] = GetPaginationHeader(page, pageSize, total);

        return movies.ToList();
    }

    // GET: api/movies?page=...&pageSize=...&title=...&genre=...&year=...&country=...&director=...&actor=...&language=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<MovieDto>>> GetMovieV2(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? title,
        [FromQuery] string? genre, [FromQuery] int? year, [FromQuery] string? country,
        [FromQuery] string? director, [FromQuery] string? actor, [FromQuery] string? language)
    {
        pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (movies, total) = await _movieService.GetFiltered(
            page, pageSize, title, genre, year, country, director, actor, language);

        HttpContext.Response.Headers.Link = GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] = GetPaginationHeader(page, pageSize, total);

        return ToPagedResult(movies, page, pageSize, total);
    }

    // GET: api/movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        return await _movieService.Get((int)id);
    }

    // GET: api/movies/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        return await _movieService.GetDetails((int)id);
    }

    // PUT: api/movies/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int? id, MovieUpdateDto movie)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _movieService.Update((int)id, movie);

        return NoContent();
    }

    // POST: api/movies
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto movie)
    {
        MovieDto dto = await _movieService.Add(movie);

        return CreatedAtAction("GetMovie", new { id = dto.Id }, dto);
    }

    // PATCH: api/movies/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
    public async Task<IActionResult> PatchMovie(int? id, [FromBody] JsonPatchDocument<MovieUpdateDto> patchDoc)
    {
        if (id == null)
        {
            return BadRequest();
        }

        MovieDetailDto movie = await _movieService.GetDetails((int)id);

        MovieUpdateDto dto = new()
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Country = movie.Country,
            Genres = movie.Genres,
            Language = movie.Language,
            Synopsis = movie.Synopsis,
            Budget = movie.Budget
        };

        patchDoc.ApplyTo(dto);

        await _movieService.Update((int)id, dto);

        return NoContent();
    }

    // DELETE: api/movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _movieService.Remove((int)id);

        return NoContent();
    }

    public static string GetLinkHeader(int page, int pageSize, int total, HttpRequest request)
    {
        string url = $"{request.Scheme}://{request.Host}{request.PathBase}{request.Path}";
        var queryString = QueryHelpers.ParseQuery(request.QueryString.ToString());

        int last = total / pageSize + ((total % pageSize) != 0 ? 1 : 0);
        if (last < 1)
        {
            last = 1;
        }

        queryString["page"] = "1";
        queryString["size"] = pageSize.ToString();
        string result = "<" + QueryHelpers.AddQueryString(url, queryString) + ">; rel=\"first\"";

        if (page > 1)
        {
            queryString["page"] = Math.Min(page - 1, last).ToString();
            result += ", <" + QueryHelpers.AddQueryString(url, queryString) + ">; rel=\"prev\"";
        }

        if (page < last)
        {
            queryString["page"] = (page + 1).ToString();
            result += ", <" + QueryHelpers.AddQueryString(url, queryString) + ">; rel=\"next\"";
        }

        queryString["page"] = last.ToString();
        result += ", <" + QueryHelpers.AddQueryString(url, queryString) + ">; rel=\"last\"";

        return result;
    }

    public static string GetPaginationHeader(int page, int pageSize, int total)
    {
        int last = total / pageSize + ((total % pageSize) != 0 ? 1 : 0);
        if (last < 1)
        {
            last = 1;
        }

        return $"{{ \"totalItems\": {total}, \"currentPage\": {page}, \"totalPages\": {last}, \"pageSize\": {pageSize} }}";
    }

    public static PagedResultDto<T> ToPagedResult<T>(IEnumerable<T> movies,
        int page, int pageSize, int total)
    {
        int last = total / pageSize + ((total % pageSize) != 0 ? 1 : 0);
        if (last < 1)
        {
            last = 1;
        }

        return new PagedResultDto<T>()
        {
            Data = [.. movies],
            Meta = new PagedResultMeta()
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = last
            }
        };
    }
}
