
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Models;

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

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movie.ToListAsync();
        }

        public async Task<Movie?> GetAsync(int id)
        {
            return await _context.Movie.FindAsync(id);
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
