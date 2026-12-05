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

        public IActorService ActorService =>
            _actorService ??= new ActorService(_unitOfWork);

        public IDirectorService DirectorService =>
            _directorService ??= new DirectorService(_unitOfWork);

        public IMovieService MovieService =>
            _movieService ??= new MovieService(_unitOfWork);

        public IReportService ReportService =>
            _reportService ??= new ReportService(_unitOfWork);

        public IReviewService ReviewService =>
            _reviewService ??= new ReviewService(_unitOfWork);

        public ServiceManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
