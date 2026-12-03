using MovieApi.DomainContracts;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ServiceManager : IServiceManager
    {
        private IUnitOfWork _unitOfWork;

        public IActorService ActorService => new ActorService(_unitOfWork);

        public IDirectorService DirectorService => new DirectorService(_unitOfWork);

        public IMovieService MovieService => new MovieService(_unitOfWork);

        public IReportService ReportService => new ReportService(_unitOfWork);

        public IReviewService ReviewService => new ReviewService(_unitOfWork);

        public ServiceManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
