using MovieApi.DomainContracts;
using MovieApi.ServiceContracts;

namespace MovieServices
{
    public class ServiceManager : IServiceManager
    {
        private IUnitOfWork _unitOfWork;

        public IActorService ActorService => new ActorService(_unitOfWork);

        public IMovieService MovieService => new MovieService(_unitOfWork);

        public IReviewService ReviewService => throw new NotImplementedException();

        public ServiceManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
