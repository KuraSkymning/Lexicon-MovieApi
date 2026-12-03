using MovieApi.Data;
using MovieApi.Models;
using MovieApi.DomainContracts;

namespace MovieApi.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieContext _context;

        public GenreRepository(MovieContext context)
        {
            _context = context;
        }

        public void Add(Genre genre)
        {
            _context.Genre.Add(genre);
        }

        public async Task<Genre?> GetAsync(string genre)
        {
            return _context.Genre.FirstOrDefault(c => c.GenreName == genre);
        }
    }
}
