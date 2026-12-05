using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<IEnumerable<GenreWithMoviesDto>> GetTop5MoviesPerGenre()
        {
            return _unitOfWork.Reports.GetTop5MoviesPerGenre();
        }

        public Task<IEnumerable<GenreWithRatingDto>> GetAverageRatingsPerGenre()
        {
            return _unitOfWork.Reports.GetAverageRatingsPerGenre();
        }

        public Task<IEnumerable<MovieDto>> GetLongestMoviesPerCountry()
        {
            return _unitOfWork.Reports.GetLongestMoviesPerCountry();
        }

        public Task<(IEnumerable<MovieDto> movies, int total)> GetMoviesWithMostReviews(int page, int pageSize)
        {
            return _unitOfWork.Reports.GetMoviesWithMostReviews(page, pageSize);
        }

        public Task<(IEnumerable<ActorDto> actors, int total)> GetMostActiveActors(int page, int pageSize)
        {
            return _unitOfWork.Reports.GetMostActiveActors(page, pageSize);
        }

        public Task<IEnumerable<string>> GetGenresByPopularity()
        {
            return _unitOfWork.Reports.GetGenresByPopularity();
        }

        public async Task CompleteAsync()
        {
            await _unitOfWork.CompleteAsync();
        }
    }
}
