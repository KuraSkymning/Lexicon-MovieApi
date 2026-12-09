using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;
using System.Text.Json;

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

    /// <summary>
    /// Hämtar en lista med filmer.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <param name="genre">Filtrera filmer efter genre.</param>
    /// <param name="year">Filtrera filmer efter år.</param>
    /// <param name="country">Filtrera filmer efter land.</param>
    /// <param name="director">Filtrera filmer efter regissörsnamn.</param>
    /// <param name="actor">Filtrera filmer efter skådespelarnamn.</param>
    /// <param name="language">Filtrera filmer efter språk.</param>
    /// <response code="200">Listan har hämtats.</response>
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

    /// <summary>
    /// Hämtar en lista med filmer.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <param name="title">Filtrera filmer efter (del av) titel.</param>
    /// <param name="genre">Filtrera filmer efter genre.</param>
    /// <param name="year">Filtrera filmer efter år.</param>
    /// <param name="country">Filtrera filmer efter land.</param>
    /// <param name="director">Filtrera filmer efter regissörsnamn.</param>
    /// <param name="actor">Filtrera filmer efter skådespelarnamn.</param>
    /// <param name="language">Filtrera filmer efter språk.</param>
    /// <response code="200">Listan har hämtats.</response>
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

    /// <summary>
    /// Hämtar en film.
    /// </summary>
    /// <param name="id">Id för filmen.</param>
    /// <response code="200">Filmen har hämtats.</response>
    /// <response code="400">Inget id angavs.</response>
    /// <response code="404">Det finns ingen film med angivet id.</response>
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

    /// <summary>
    /// Hämtar en film, med detaljerad information.
    /// </summary>
    /// <param name="id">Id för filmen.</param>
    /// <response code="200">Filmen har hämtats.</response>
    /// <response code="400">Inget id angavs.</response>
    /// <response code="404">Det finns ingen film med angivet id.</response>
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

    /// <summary>
    /// Uppdaterar en film.
    /// </summary>
    /// <param name="id">Id för filmen.</param>
    /// <param name="movie">Uppdaterad information om filmen.</param>
    /// <response code="204">Filmen har uppdaterats.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen film med angivet id.</response>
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

    /// <summary>
    /// Uppdaterar en film.
    /// </summary>
    /// <param name="id">Id för filmen.</param>
    /// <param name="patchDoc">Uppdaterad information om filmen.</param>
    /// <response code="204">Filmen har uppdaterats.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen film med angivet id.</response>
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

    /// <summary>
    /// Lägger till en ny film.
    /// </summary>
    /// <param name="movie">Information om filmen.</param>
    /// <response code="204">Filmen har skapats.</response>
    /// <response code="400">Felaktig indata.</response>
    // POST: api/movies
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto movie)
    {
        MovieDto dto = await _movieService.Add(movie);

        return CreatedAtAction("GetMovie", new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Tar bort en film.
    /// </summary>
    /// <param name="id">Id för filmen.</param>
    /// <response code="204">Filmen har tagits bort.</response>
    /// <response code="400">Inget id angivet.</response>
    /// <response code="404">Det finns ingen film med angivet id.</response>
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

        PagedResultMeta pm = new()
        {
            TotalItems = total,
            CurrentPage = page,
            TotalPages = last,
            PageSize = pageSize
        };

        return JsonSerializer.Serialize(pm);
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
