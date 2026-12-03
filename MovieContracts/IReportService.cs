using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IReportService
    {
        Task<IEnumerable<GenreWithMoviesDto>> GetTop5MoviesPerGenre();
        Task<IEnumerable<GenreWithRatingDto>> GetAverageRatingsPerGenre();
        Task<IEnumerable<MovieDto>> GetLongestMoviesPerCountry();
        Task<(IEnumerable<MovieDto> movies, int total)> GetMoviesWithMostReviews(int page, int pageSize);
        Task<(IEnumerable<ActorDto> actors, int total)> GetMostActiveActors(int page, int pageSize);
        Task<IEnumerable<string>> GetGenresByPopularity();
    }
}
