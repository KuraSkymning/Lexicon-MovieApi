using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IMovieService
    {
        Task<(IEnumerable<MovieDto> movies, int total)> GetFilteredAsync(
            int page, int pageSize, string? genre, int? year, string? country,
            string? director, string? actor, string? language);
        Task<MovieDto> Get(int id);
        Task<MovieDetailDto> GetDetails(int id);
        Task<MovieDto> Add(MovieCreateDto movie);
        void Update(int id, MovieUpdateDto movie);
        void Remove(int id);
    }
}
