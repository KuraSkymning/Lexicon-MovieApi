using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieContext _context;
    public MoviesController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Movies?genre=...&year=...&country=...&director=...&actor=...&language=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie(
        [FromQuery] string? genre, [FromQuery] int? year, [FromQuery] string? country,
        [FromQuery] string? director, [FromQuery] string? actor, [FromQuery] string? language,
        [FromQuery] int page, [FromQuery] int size)
    {
        IQueryable<Movie> result = _context.Movie
            .AsNoTracking()
            .Include(m => m.Country)
            .Include(m => m.Genres);

        if (genre != null)
        {
            result = result.Where(m => m.Genres.Any(g => g.GenreName == genre));
        }
        if (year != null)
        {
            result = result.Where(m => m.Year == year);
        }
        if (country != null)
        {
            result = result.Where(m => m.Country != null && m.Country.CountryName == country);
        }
        if (director != null)
        {
            result = result.Where(m => m.Director != null && m.Director.Name == director);
        }
        if (actor != null)
        {
            result = result.Where(m => m.Actors.Any(a => a.Name == actor));
        }
        if (language != null)
        {
            result = result.Where(m => m.Details != null && m.Details.Language == language);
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
        HttpContext.Response.Headers.Link = GetLinkHeader(page, size, total, Request);

        return await result.Select(m => MovieToMovieDto(m)).ToListAsync();
    }

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        Movie? movie = await _context.Movie
            .AsNoTracking()
            .Include(m => m.Country)
            .Include(m => m.Genres)
            .FirstOrDefaultAsync(m => m.Id == id);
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
        Movie? movie = await _context.Movie
            .AsNoTracking()
            .Include(m => m.Genres)
            .Include(m => m.Country)
            .Include(m => m.Director)
            .Include(m => m.Details)
            .Include(m => m.Actors)
            .Include(m => m.Reviews)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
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
            Actors = [.. movie.Actors.Select(a => new ActorWithRoleDto() {
                Actor = new ActorDto() {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                },
                Role = _context.MovieActor.Find(movie.Id, a.Id)?.Role
            })],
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

        Movie? existingMovie = await _context.Movie
            .Include(m => m.Genres)
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (existingMovie == null)
        {
            return NotFound();
        }

        existingMovie.Title = movie.Title;
        existingMovie.Year = movie.Year;
        existingMovie.Duration = movie.Duration;
        existingMovie.Country = movie.Country != null ? await GetCountry(movie.Country) : null;

        List<Genre> genres = await GetGenres(movie.Genres);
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

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Movies
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
    {
        Movie m = new()
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genres = await GetGenres(movie.Genres),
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

        _context.Movie.Add(m);

        await _context.SaveChangesAsync();

        MovieDto movieDto = MovieToMovieDto(m);
        return CreatedAtAction("GetMovie", new { id = m.Id }, movieDto);
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        Movie? movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movie.Remove(movie);

        await _context.SaveChangesAsync();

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
        Country? result = await _context.Country
            .FirstOrDefaultAsync(c => c.CountryName == country);
        if (result == null)
        {
            result = new Country() { CountryName = country };
            _context.Country.Add(result);
        }
        return result;
    }

    private async Task<List<Genre>> GetGenres(IEnumerable<string> genreNames)
    {
        genreNames = genreNames.Distinct();
        List<Genre> existingGenres = await _context.Genre
            .Where(g => genreNames.Contains(g.GenreName))
            .ToListAsync();

        List<Genre> genres = [];
        foreach (string name in genreNames)
        {
            Genre? genre = existingGenres.Find(g => g.GenreName == name);
            if (genre == null)
            {
                genre = new Genre() { GenreName = name };
                _context.Genre.Add(genre);
            }
            genres.Add(genre);
        }

        return genres;
    }

    public static string GetLinkHeader(int page, int pagesize, int total, HttpRequest request)
    {
        string url = $"{request.Scheme}://{request.Host}{request.PathBase}{request.Path}";
        var queryString = QueryHelpers.ParseQuery(request.QueryString.ToString());

        int last = total / pagesize + ((total % pagesize) != 0 ? 1 : 0);
        if (last < 1)
        {
            last = 1;
        }

        queryString["page"] = "1";
        queryString["size"] = pagesize.ToString();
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
}
