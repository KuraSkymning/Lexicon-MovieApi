using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<(IEnumerable<Movie> movies, int total)> GetFilteredAsync(
            int page,
            int pageSize,
            string? genre,
            int? year,
            string? country,
            string? director,
            string? actor,
            string? language);
        Task<Movie?> GetAsync(int id);
        Task<Movie?> GetDetailedAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}
