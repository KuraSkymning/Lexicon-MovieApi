using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IMovieService
    {
        Task<(IEnumerable<MovieDto> movies, int total)> GetFiltered(
            int page, int pageSize, string? orderBy, MovieFilter filter);
        Task<MovieDto> Get(int id);
        Task<MovieDetailDto> GetDetails(int id);
        Task<MovieDto> Add(MovieCreateDto movie);
        Task Update(int id, MovieUpdateDto movie);
        Task Remove(int id);
        Task<IEnumerable<string>> GetGenres();
    }
}
