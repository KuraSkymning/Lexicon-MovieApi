using MovieApi.Models;

namespace MovieApi.ServiceContracts
{
    public interface IMovieService
    {
        Task<(IEnumerable<Movie> movies, int total)> GetFilteredAsync(
            int page,
            int pageSize,
            string? genre,
            int? year,
            string? country,
            string? director,
            string? actor,
            string? language);
        Task<Movie?> MustGetAsync(int id);
        Task<Movie?> MustGetDetailedAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);

        Task<Genre?> GetGenreAsync(string genre);

        Task<Country?> GetCountryAsync(string country);
        void AddCountry(Country country);

        Task<MovieActor?> GetMovieActorAsync(int movieId, int actorId);
        void AddMovieActor(MovieActor movieActor);

        Task CompleteAsync();
    }
}
