using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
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
                //.Include(m => m.Country)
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

        public async Task<(IEnumerable<Movie> movies, int total)>
            GetFilteredAsync(int page, int pageSize, string? title,
                string? genre, int? year, string? country,
                string? director, string? actor, string? language)
        {
            IQueryable<Movie> movies = _context.Movie.AsNoTracking()
                .Include(m => m.Country)
                .Include(m => m.Genres);

            if (title != null)
            {
                movies = movies.Where(m => m.Title.Contains(title));
            }
            if (genre != null)
            {
                movies = movies.Where(m => m.Genres.Any(g => g.GenreName == genre));
            }
            if (year != null)
            {
                movies = movies.Where(m => m.Year == year);
            }
            if (country != null)
            {
                movies = movies.Where(m => m.Country != null && m.Country.CountryName == country);
            }
            if (director != null)
            {
                movies = movies.Where(m => m.Director != null && m.Director.Name == director);
            }
            if (actor != null)
            {
                movies = movies.Where(m => m.Actors.Any(a => a.Name == actor));
            }
            if (language != null)
            {
                movies = movies.Where(m => m.Details != null && m.Details.Language == language);
            }

            movies = movies.OrderBy(m => m.Id);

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
