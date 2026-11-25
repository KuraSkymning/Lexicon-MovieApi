using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieContext _context;
    public MoviesController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Movies?genre=...&year=...&actor=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie(
        [FromQuery] string? genre, [FromQuery] int? year, [FromQuery] string? actor)
    {
        var result = _context.Movie.AsQueryable();
        if (year != null)
        {
            result = result.Where(m => m.Year == year);
        }
        if (genre != null)
        {
            result = result.Include(m => m.Genres)
                .Where(m => m.Genres.Any(g => g.GenreName == genre));
        }
        if (actor != null)
        {
            result = result.Include(m => m.Actors)
                .Where(m => m.Actors.Any(a => a.Name == actor));
        }

        return await result.Select(m => new MovieDto()
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Duration = m.Duration,
            Genres = m.Genres.Select(g => g.GenreName).ToArray()
        }).ToListAsync();
    }

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        Movie? movie = await _context.Movie
            .Include(m => m.Genres)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return new MovieDto()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genres = [.. movie.Genres.Select(g => g.GenreName)],
        };
    }

    // GET: api/Movies/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        Movie? movie = await _context.Movie
            .Include(m => m.Genres)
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
            Synopsis = movie.Details?.Synopsis,
            Language = movie.Details?.Language,
            Budget = movie.Details?.Budget,
            Actors = [.. movie.Actors.Select(a => new ActorDto() {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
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

        List<Genre> genres = await GetGangres(movie.Genres);
        foreach (Genre genre in existingMovie.Genres)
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
        List<Genre> genres = await GetGangres(movie.Genres);

        Movie m = new()
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genres = genres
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

        MovieDto movieDto = new()
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Duration = m.Duration,
            Genres = [.. m.Genres.Select(g => g.GenreName)]
        };

        return CreatedAtAction("GetMovie", new { id = m.Id }, movieDto);
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movie.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<List<Genre>> GetGangres(IEnumerable<string> genreNames)
    {
        genreNames = genreNames.Distinct();
        List<Genre> existingGenres =
            await _context.Genre.Where(g => genreNames.Contains(g.GenreName)).ToListAsync();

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
}
