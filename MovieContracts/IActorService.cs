using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IActorService
    {
        Task<(IEnumerable<ActorDto> actors, int total)> GetFilteredAsync(int page, int pageSize, int? birthYear);
        Task<ActorDto> Get(int id);
        Task<ActorWithMoviesDto> GetDetailed(int id);
        Task<bool> AnyAsync(int id);
        Task<ActorDto> Add(ActorCreateDto actor);
        void AddMovieActor(int movieId, int actorId);
        void AddMovieActorRole(int movieId, MovieActorCreateDto movieActor);
        void Update(int id, ActorUpdateDto actor);
        void Remove(int id);
    }
}
