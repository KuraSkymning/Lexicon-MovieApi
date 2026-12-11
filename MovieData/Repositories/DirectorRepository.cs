using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class DirectorRepository : IDirectorRepository
    {
        private readonly MovieContext _context;

        public DirectorRepository(MovieContext context)
        {
            _context = context;
        }

        public void Add(Director director)
        {
            _context.Director.Add(director);
        }

        public async Task<Director?> GetAsync(int id)
        {
            return await _context.Director
                .Include(a => a.Movies)
                .ThenInclude(m => m.Genres)
                .Include(a => a.Movies)
                .ThenInclude(m => m.Country)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<(IEnumerable<Director> directors, int total)> GetFilteredAsync(
            int page, int pageSize, string? orderBy, PersonFilter filter)
        {
            IQueryable<Director> directors = _context.Director.AsNoTracking()
                .Include(d => d.Movies)
                .ThenInclude(m => m.Genres)
                .Include(d => d.Movies)
                .ThenInclude(m => m.Country);

            if (filter.Name != null)
            {
                directors = directors.Where(m => m.Name.Contains(filter.Name));
            }
            if (filter.BirthYear != null)
            {
                directors = directors.Where(a => a.BirthYear == filter.BirthYear);
            }

            directors = orderBy switch
            {
                "birthyear" => directors.OrderBy(d => d.BirthYear),
                "name" => directors.OrderBy(d => d.Name),
                _ => directors.OrderBy(d => d.Id),
            };

            int total = await directors.CountAsync();
            if (page > 1)
            {
                directors = directors.Skip((page - 1) * pageSize);
            }
            var result = await directors.Take(pageSize).ToListAsync();

            return (directors: result, total);
        }

        public async void Remove(Director director)
        {
            _context.Director.Remove(director);
        }

        public async void Update(Director director)
        {
            _context.Director.Update(director);
        }
    }
}
