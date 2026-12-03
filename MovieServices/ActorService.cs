using MovieApi.DomainContracts;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<Actor> actors, int total)> GetFilteredAsync(int page, int pageSize, int? birthYear)
        {
            return await _unitOfWork.Actors.GetFilteredAsync(page, pageSize, birthYear);
        }

        public async Task<Actor?> GetAsync(int id)
        {
            return await _unitOfWork.Actors.GetAsync(id);
        }

        public async Task<Actor?> GetDetailedAsync(int id)
        {
            return await _unitOfWork.Actors.GetDetailedAsync(id);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _unitOfWork.Actors.AnyAsync(id);
        }

        public void Add(Actor actor)
        {
            _unitOfWork.Actors.Add(actor);
        }

        public void Update(Actor actor)
        {
            _unitOfWork.Actors.Update(actor);
        }

        public void Remove(Actor actor)
        {
            _unitOfWork.Actors.Remove(actor);
        }

        public async Task CompleteAsync()
        {
            await _unitOfWork.CompleteAsync();
        }
    }
}
