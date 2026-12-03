using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class MovieActorRepository : IMovieActorRepository
    {
        private readonly MovieContext _context;

        public MovieActorRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<MovieActor?> GetAsync(int movieId, int actorId)
        {
            return await _context.MovieActor.FindAsync(movieId, actorId);
        }

        public void Add(MovieActor movieActor)
        {
            throw new NotImplementedException();
        }
    }
}
