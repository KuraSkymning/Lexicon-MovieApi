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

        public async Task<IEnumerable<GenreWithMoviesDto>> GetTop5MoviesPerGenre()
        {
            return await _unitOfWork.Reports.GetTop5MoviesPerGenre();
        }

        public async Task<IEnumerable<GenreWithRatingDto>> GetAverageRatingsPerGenre()
        {
            return await _unitOfWork.Reports.GetAverageRatingsPerGenre();
        }

        public async Task<IEnumerable<MovieDto>> GetLongestMoviesPerCountry()
        {
            return await _unitOfWork.Reports.GetLongestMoviesPerCountry();
        }

        public async Task<(IEnumerable<MovieDto> movies, int total)> GetMoviesWithMostReviews(int page, int pageSize)
        {
            return await _unitOfWork.Reports.GetMoviesWithMostReviews(page, pageSize);
        }

        public async Task<(IEnumerable<ActorDto> actors, int total)> GetMostActiveActors(int page, int pageSize)
        {
            return await _unitOfWork.Reports.GetMostActiveActors(page, pageSize);
        }

        public async Task<IEnumerable<string>> GetGenresByPopularity()
        {
            return await _unitOfWork.Reports.GetGenresByPopularity();
        }

        public async Task CompleteAsync()
        {
            await _unitOfWork.CompleteAsync();
        }
    }
}
