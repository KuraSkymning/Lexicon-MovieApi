using MovieApi.DomainContracts;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private IActorService? _actorService;
        private IDirectorService? _directorService;
        private IMovieService? _movieService;
        private IReportService? _reportService;
        private IReviewService? _reviewService;

        public IActorService ActorService
        {
            get
            {
                _actorService ??= new ActorService(_unitOfWork);
                return _actorService;
            }
        }

        public IDirectorService DirectorService
        {
            get
            {
                _directorService ??= new DirectorService(_unitOfWork);
                return _directorService;
            }
        }

        public IMovieService MovieService
        {
            get
            {
                _movieService ??= new MovieService(_unitOfWork);
                return _movieService;
            }
        }

        public IReportService ReportService
        {
            get
            {
                _reportService ??= new ReportService(_unitOfWork);
                return _reportService;
            }
        }

        public IReviewService ReviewService
        {
            get
            {
                _reviewService ??= new ReviewService(_unitOfWork);
                return _reviewService;
            }
        }

        public ServiceManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
