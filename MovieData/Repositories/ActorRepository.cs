
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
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

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _context.Actor.ToListAsync();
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
