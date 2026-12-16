using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly MovieContext _context;

        public ReportRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GenreWithRatingDto>> GetAverageRatingsPerGenre()
        {
            IQueryable<GenreWithRatingDto> result = _context.Movie
                .AsNoTracking()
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
                .OrderByDescending(gwr => gwr.AverageRating);

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<string>> GetGenresByPopularity()
        {
            return await _context.Genre
                .AsNoTracking()
                .OrderByDescending(g => g.Movies.Count)
                .Select(g => g.GenreName)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovieDto>> GetLongestMoviesPerCountry()
        {
            return await _context.Movie
                .AsNoTracking()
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

        public async Task<(IEnumerable<ActorDto> actors, int total)> GetMostActiveActors(int page, int pageSize)
        {
            IQueryable<Actor> result = _context.Actor
                .AsNoTracking()
                .OrderByDescending(a => a.Movies.Count);

            int total = await result.CountAsync();
            if (page > 1)
            {
                result = result.Skip((page - 1) * pageSize);
            }
            result = result.Take(pageSize);

            var actors = await result.Select(a => new ActorDto()
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear,
            }).ToListAsync();

            return (actors, total);
        }

        public async Task<IEnumerable<GenreWithMoviesDto>> GetTop5MoviesPerGenre()
        {
            return await _context.Movie
                .AsNoTracking()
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
                .OrderBy(gr => gr.Key)
                .Select(gr =>
                    new GenreWithMoviesDto()
                    {
                        Genre = gr.Key,
                        Movies = gr.OrderByDescending(x => x.AverageRating)
                            .Take(5)
                            .Select(x => new MovieDto()
                            {
                                Id = x.Movie.Id,
                                Title = x.Movie.Title,
                                Year = x.Movie.Year,
                                Duration = x.Movie.Duration,
                                Genres = x.Movie.Genres.Select(g => g.GenreName).ToList(),
                                Country = x.Movie.Country == null ? null : x.Movie.Country.CountryName,
                            }).ToList()
                    }
                )
                .ToListAsync();
        }

        public async Task<(IEnumerable<MovieDto> movies, int total)> GetMoviesWithMostReviews(int page, int pageSize)
        {
            IQueryable<Movie> result = _context.Movie
                .AsNoTracking()
                .OrderByDescending(m => m.Reviews.Count);

            int total = await result.CountAsync();
            if (page > 1)
            {
                result = result.Skip((page - 1) * pageSize);
            }
            result = result.Take(pageSize);

            var r = await result.Select(m => new MovieDto()
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration,
                Genres = m.Genres.Select(g => g.GenreName).ToList(),
                Country = m.Country != null ? m.Country.CountryName : null
            }).ToListAsync();

            return (movies: r, total);
        }
    }
}
