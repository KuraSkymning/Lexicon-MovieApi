using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IMovieService
    {
        Task<(IEnumerable<MovieDto> movies, int total)> GetFiltered(
            int page, int pageSize, string? title, string? genre, int? year,
            string? country, string? director, string? actor, string? language);
        Task<MovieDto> Get(int id);
        Task<MovieDetailDto> GetDetails(int id);
        Task<MovieDto> Add(MovieCreateDto movie);
        Task Update(int id, MovieUpdateDto movie);
        Task Remove(int id);
        Task<IEnumerable<string>> GetGenres();
    }
}
