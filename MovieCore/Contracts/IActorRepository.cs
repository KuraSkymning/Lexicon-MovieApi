using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IActorRepository
    {
        Task<(IEnumerable<Actor> actors, int total)> GetFilteredAsync(
            int page, int pageSize, string? orderBy, PersonFilter filter);
        Task<Actor?> GetAsync(int id);
        Task<Actor?> GetDetailedAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);
    }
}
