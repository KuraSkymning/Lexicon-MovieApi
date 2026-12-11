using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IActorService
    {
        Task<(IEnumerable<ActorDto> actors, int total)> GetFiltered(
            int page, int pageSize, string? orderBy, PersonFilter filter);
        Task<ActorWithMoviesDto> Get(int id);
        Task<ActorDto> Add(ActorCreateDto actor);
        Task AddMovieActor(int movieId, int actorId);
        Task AddMovieActorRole(int movieId, MovieActorCreateDto movieActor);
        Task Update(int id, ActorUpdateDto actor);
        Task Remove(int id);
    }
}
