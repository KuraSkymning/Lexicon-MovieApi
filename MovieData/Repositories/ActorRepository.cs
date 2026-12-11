using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly MovieContext _context;

        public ActorRepository(MovieContext context)
        {
            _context = context;
        }

        public void Add(Actor actor)
        {
            _context.Actor.Add(actor);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return (await _context.Actor.FindAsync(id)) != null;
        }

        public async Task<Actor?> GetDetailedAsync(int id)
        {
            return await _context.Actor
                .AsNoTracking()
                .Include(a => a.Movies)
                .ThenInclude(m => m.Genres)
                .Include(a => a.Movies)
                .ThenInclude(m => m.Country)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<(IEnumerable<Actor> actors, int total)> GetFilteredAsync(
            int page, int pageSize, string? orderBy, PersonFilter filter)
        {
            IQueryable<Actor> actors = _context.Actor.AsNoTracking();

            if (filter.Name != null)
            {
                actors = actors.Where(m => m.Name.Contains(filter.Name));
            }
            if (filter.BirthYear != null)
            {
                actors = actors.Where(a => a.BirthYear == filter.BirthYear);
            }

            actors = orderBy switch
            {
                "birthyear" => actors.OrderBy(a => a.BirthYear),
                "name" => actors.OrderBy(a => a.Name),
                _ => actors.OrderBy(a => a.Id),
            };

            int total = await actors.CountAsync();
            if (page > 1)
            {
                actors = actors.Skip((page - 1) * pageSize);
            }
            var result = await actors.Take(pageSize).ToListAsync();

            return (actors: result, total);
        }

        public async Task<Actor?> GetAsync(int id)
        {
            return await _context.Actor.FindAsync(id);
        }

        public async void Remove(Actor actor)
        {
            _context.Actor.Remove(actor);
        }

        public async void Update(Actor actor)
        {
            _context.Actor.Update(actor);
        }
    }
}
