using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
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

    // GET: api/Movies?genre=...&year=...&country=...&director=...&actor=...&language=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie(
        [FromQuery] string? genre, [FromQuery] int? year, [FromQuery] string? country,
        [FromQuery] string? director, [FromQuery] string? actor, [FromQuery] string? language,
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (movies, total) = await _movieService.GetFilteredAsync(
            page, pageSize, genre, year, country, director, actor, language);

        HttpContext.Response.Headers.Link = GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] = GetPaginationHeader(page, pageSize, total);

        return movies.Select(m => MovieToMovieDto(m)).ToList();
    }

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        Movie? movie = await _movieService.MustGetAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        return MovieToMovieDto(movie);
    }

    // GET: api/Movies/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        Movie? movie = await _movieService.MustGetDetailedAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        List<ActorWithRoleDto> actors = [];

        foreach (Actor actor in movie.Actors)
        {
            MovieActor? movieActor = await _movieService.GetMovieActorAsync(movie.Id, actor.Id);

            actors.Add(new ActorWithRoleDto
            {
                Actor = new ActorDto
                {
                    Id = actor.Id,
                    Name = actor.Name,
                    BirthYear = actor.BirthYear
                },
                Role = movieActor?.Role
            });
        }

        return new MovieDetailDto()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genres = [.. movie.Genres.Select(g => g.GenreName)],
            Country = movie.Country?.CountryName,
            Synopsis = movie.Details?.Synopsis,
            Language = movie.Details?.Language,
            Budget = movie.Details?.Budget,
            Director = movie.Director != null ? new DirectorDto()
            {
                Id = movie.Director.Id,
                Name = movie.Director.Name,
                BirthYear = movie.Director.BirthYear,
            } : null,
            Actors = actors,
            Reviews = [.. movie.Reviews.Select(r => new ReviewDto() {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })]
        };
    }

    // PUT: api/Movies/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int? id, MovieUpdateDto movie)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Movie? existingMovie = await _movieService.MustGetAsync((int)id);

        if (existingMovie == null)
        {
            return NotFound();
        }

        existingMovie.Title = movie.Title;
        existingMovie.Year = movie.Year;
        existingMovie.Duration = movie.Duration;
        existingMovie.Country = movie.Country != null ? await GetCountry(movie.Country) : null;

        var (genres, unknownGenre) = await GetGenres(movie.Genres);

        if (unknownGenre != null)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Okänd genre",
                detail: $"Okänd genre: {unknownGenre}");
        }

        foreach (Genre genre in existingMovie.Genres.ToList())
        {
            if (!genres.Contains(genre))
            {
                existingMovie.Genres.Remove(genre);
            }
        }
        foreach (Genre genre in genres)
        {
            if (!existingMovie.Genres.Contains(genre))
            {
                existingMovie.Genres.Add(genre);
            }
        }

        if (movie.Synopsis != null || movie.Language != null || movie.Budget != null)
        {
            existingMovie.Details ??= new MovieDetails();
            existingMovie.Details.Synopsis = movie.Synopsis;
            existingMovie.Details.Language = movie.Language;
            existingMovie.Details.Budget = movie.Budget;
        }
        else if (existingMovie.Details != null)
        {
            existingMovie.Details = null;
        }

        _movieService.Update(existingMovie);

        await _movieService.CompleteAsync();

        return NoContent();
    }

    // POST: api/Movies
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
    {
        var (genres, unknownGenre) = await GetGenres(movie.Genres);

        if (unknownGenre != null)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Okänd genre",
                detail: $"Okänd genre: {unknownGenre}");
        }

        Movie m = new()
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genres = genres,
            Country = movie.Country != null ? await GetCountry(movie.Country) : null
        };

        if (movie.Synopsis != null || movie.Language != null || movie.Budget != null)
        {
            m.Details = new MovieDetails()
            {
                Synopsis = movie.Synopsis,
                Language = movie.Language,
                Budget = movie.Budget
            };
        }

        _movieService.Add(m);

        await _movieService.CompleteAsync();

        return CreatedAtAction("GetMovie", new { id = m.Id }, MovieToMovieDto(m));
    }

    // PATCH: api/Movies/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
    public async Task<IActionResult> PatchMovie(int? id, [FromBody] JsonPatchDocument<MoviePatchDto> patchDoc)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Movie? movie = await _movieService.MustGetAsync((int)id);

        if (movie == null)
        {
            return NotFound();
        }

        MoviePatchDto dto = new()
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Country = movie.Country?.CountryName,
            Genres = movie.Genres.Select(g => g.GenreName).ToList(),
            Language = movie.Details?.Language,
            Synopsis = movie.Details?.Synopsis,
            Budget = movie.Details?.Budget,
        };

        patchDoc.ApplyTo(dto);

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.Country = dto.Country != null ? await GetCountry(dto.Country) : null;

        var (genres, unknownGenre) = await GetGenres(dto.Genres);

        if (unknownGenre != null)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Okänd genre",
                detail: $"Okänd genre: {unknownGenre}");
        }

        foreach (Genre genre in movie.Genres.ToList())
        {
            if (!genres.Contains(genre))
            {
                movie.Genres.Remove(genre);
            }
        }
        foreach (Genre genre in genres)
        {
            if (!movie.Genres.Contains(genre))
            {
                movie.Genres.Add(genre);
            }
        }

        if (dto.Synopsis != null || dto.Language != null || dto.Budget != null)
        {
            movie.Details ??= new MovieDetails();
            movie.Details.Synopsis = dto.Synopsis;
            movie.Details.Language = dto.Language;
            movie.Details.Budget = dto.Budget;
        }
        else if (movie.Details != null)
        {
            movie.Details = null;
        }

        _movieService.Update(movie);

        await _movieService.CompleteAsync();

        return NoContent();
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        if (id == null)
            return BadRequest();

        Movie? movie = await _movieService.MustGetAsync((int)id);

        if (movie == null)
        {
            return NotFound();
        }

        _movieService.Remove(movie);

        await _movieService.CompleteAsync();

        return NoContent();
    }

    public static MovieDto MovieToMovieDto(Movie movie)
    {
        return new MovieDto()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genres = [.. movie.Genres.Select(g => g.GenreName)],
            Country = movie.Country?.CountryName,
        };
    }

    private async Task<Country> GetCountry(string country)
    {
        Country? result = await _movieService.GetCountryAsync(country);

        if (result == null)
        {
            result = new Country() { CountryName = country };
            _movieService.AddCountry(result);
            await _movieService.CompleteAsync();
        }

        return result;
    }

    private async Task<(List<Genre>, string?)> GetGenres(IEnumerable<string> genreNames)
    {
        genreNames = genreNames.Distinct();

        List<Genre> genres = [];
        foreach (string g in genreNames)
        {
            Genre? gen = await _movieService.GetGenreAsync(g);
            if (gen == null)
            {
                return ([], g);
            }
            genres.Add(gen);
        }

        return (genres, null);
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
}
