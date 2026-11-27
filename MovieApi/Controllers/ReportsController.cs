using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly MovieContext _context;
        public ReportsController(MovieContext context)
        {
            _context = context;
        }

        // GET: api/reports/movies/top-5-per-genre
        [HttpGet("movies/top-5-per-genre")]
        public async Task<ActionResult<IEnumerable<GenreWithMoviesDto>>> GetTop5()
        {
            return await _context.Movie
                .Include(m => m.Country)
                .Include(m => m.Genres)
                .Select(m => new
                {
                    Movie = m,
                    AverageRating = m.Reviews.Average(r => r.Rating)
                })
                .SelectMany(x => x.Movie.Genres, (x, genre) => new
                {
                    x.Movie,
                    x.AverageRating,
                    genre.GenreName
                })
                .GroupBy(x => x.GenreName)
                .Select(gr =>
                    new GenreWithMoviesDto()
                    {
                        Genre = gr.Key,
                        Movies = gr.OrderByDescending(x => x.AverageRating)
                            .Take(5)
                            .Select(x => MoviesController.MovieToMovieDto(x.Movie))
                            .ToList()
                    }
                )
                .OrderBy(gr => gr.Genre)
                .ToListAsync();
        }

        // GET: api/reports/movies/average-ratings
        [HttpGet("movies/average-ratings")]
        public async Task<ActionResult<IEnumerable<GenreWithRatingDto>>> GetAverageRatings()
        {
            return await _context.Movie
                .SelectMany(m => m.Genres, (movie, genre) => new
                {
                    Movie = movie,
                    Genre = genre
                })
                .SelectMany(x => x.Movie.Reviews, (x, review) => new
                {
                    x.Genre.GenreName,
                    review.Rating
                })
                .GroupBy(x => x.GenreName)
                .Select(gr =>
                    new GenreWithRatingDto()
                    {
                        Genre = gr.Key,
                        AverageRating = Math.Round(gr.Average(r => r.Rating), 3)
                    }
                )
                .OrderByDescending(gwr => gwr.AverageRating)
                .ToListAsync();
        }

        // GET: /api/reports/movies/longest-per-country
        [HttpGet("movies/longest-per-country")]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetLongestPerCountry()
        {
            return await _context.Movie
                .Include(m => m.Country)
                .Include(m => m.Genres)
                .Select(m => new MovieDto()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Duration = m.Duration,
                    Genres = m.Genres.Select(g => g.GenreName).ToList(),
                    Country = m.Country != null ? m.Country.CountryName : null
                })
                .GroupBy(m => m.Country)
                .Select(gr => gr.OrderByDescending(m => m.Duration).First())
                .ToListAsync();
        }

        [HttpGet("movies/with-most-reviews")]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetWithMostReviews()
        {
            return await _context.Movie
                .OrderByDescending(m => m.Reviews.Count)
                .Select(m => new MovieDto()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Duration = m.Duration,
                    Genres = m.Genres.Select(g => g.GenreName).ToList(),
                    Country = m.Country != null ? m.Country.CountryName : null
                })
                .ToListAsync();
        }

        // GET: /api/reports/actors/most-active
        [HttpGet("actors/most-active")]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetMostActive()
        {
            return await _context.Actor
                .OrderByDescending(a => a.Movies.Count)
                .Select(a => new ActorDto()
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear,
                }).ToListAsync();
        }

        [HttpGet("genres/popular")]
        public async Task<ActionResult<IEnumerable<string>>> GetGenresPopular()
        {
            return await _context.Genre
                .OrderByDescending(g => g.Movies.Count)
                .Select(g => g.GenreName)
                .ToListAsync();
        }
    }
}
