using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IMovieActorRepository
    {
        Task<MovieActor?> GetAsync(int movieId, int actorId);
        void Add(MovieActor movieActor);
    }
}
