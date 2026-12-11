using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Linq.Expressions;

namespace MovieApi.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieContext _context;

        public MovieRepository(MovieContext context)
        {
            _context = context;
        }

        public async void Add(Movie movie)
        {
            _context.Movie.Add(movie);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return (await _context.Movie.FindAsync(id)) != null;
        }

        public async Task<bool> AnyAsync(Expression<Func<Movie, bool>> pm)
        {
            return await _context.Movie.AsNoTracking().FirstOrDefaultAsync(pm) != null;
        }

        public async Task<Movie?> GetAsync(int id)
        {
            return _context.Movie
                .Include(m => m.Details)
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .FirstOrDefault(m => m.Id == id);
        }

        public async Task<Movie?> GetDetailedAsync(int id)
        {
            return await _context.Movie
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .Include(m => m.Director)
                .Include(m => m.Details)
                .Include(m => m.Actors)
                .Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<(IEnumerable<Movie> movies, int total)> GetFilteredAsync(
            int page, int pageSize, string? orderBy, MovieFilter filter)
        {
            IQueryable<Movie> movies = _context.Movie.AsNoTracking()
                .Include(m => m.Country)
                .Include(m => m.Genres);

            if (filter.Title != null)
            {
                movies = movies.Where(m => m.Title.Contains(filter.Title));
            }
            if (filter.Genre != null)
            {
                movies = movies.Where(m => m.Genres.Any(g => g.GenreName == filter.Genre));
            }
            if (filter.Year != null)
            {
                movies = movies.Where(m => m.Year == filter.Year);
            }
            if (filter.Country != null)
            {
                movies = movies.Where(m => m.Country != null && m.Country.CountryName == filter.Country);
            }
            if (filter.Director != null)
            {
                movies = movies.Where(m => m.Director != null && m.Director.Name == filter.Director);
            }
            if (filter.Actor != null)
            {
                movies = movies.Where(m => m.Actors.Any(a => a.Name == filter.Actor));
            }
            if (filter.Language != null)
            {
                movies = movies.Where(m => m.Details != null && m.Details.Language == filter.Language);
            }

            switch (orderBy)
            {
                case "title":
                    movies = movies.OrderBy(m => m.Title);
                    break;
                case "year":
                    movies = movies.OrderBy(m => m.Year);
                    break;
                default:
                    movies = movies.OrderBy(m => m.Id);
                    break;
            }

            int total = await movies.CountAsync();
            if (page > 1)
            {
                movies = movies.Skip((page - 1) * pageSize);
            }
            var result = await movies.Take(pageSize).ToListAsync();

            return (movies: result, total);
        }

        public async void Remove(Movie movie)
        {
            _context.Movie.Remove(movie);
        }

        public async void Update(Movie movie)
        {
            _context.Movie.Update(movie);
        }
    }
}
