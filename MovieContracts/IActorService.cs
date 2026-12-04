using MovieApi.Models;

namespace MovieApi.ServiceContracts
{
    public interface IActorService
    {
        Task<(IEnumerable<Actor> actors, int total)> GetFilteredAsync(int page, int pageSize, int? birthYear);
        Task<Actor?> MustGetAsync(int id);
        Task<Actor?> MustGetDetailedAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);
        Task CompleteAsync();
    }
}
