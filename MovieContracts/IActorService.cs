using MovieApi.Models;

namespace MovieApi.ServiceContracts
{
    public interface IActorService
    {
        Task<(IEnumerable<Actor> actors, int total)> GetFilteredAsync(int page, int pageSize, int? birthYear);
        Task<Actor?> GetAsync(int id);
        Task<Actor?> GetDetailedAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);
        Task CompleteAsync();
    }
}
