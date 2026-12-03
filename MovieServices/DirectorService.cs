using MovieApi.DomainContracts;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class DirectorService : IDirectorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DirectorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<Director> directors, int total)> GetFilteredAsync(int page, int pageSize, int? birthYear)
        {
            return await _unitOfWork.Directors.GetFilteredAsync(page, pageSize, birthYear);
        }

        public async Task<Director?> GetAsync(int id)
        {
            return await _unitOfWork.Directors.GetAsync(id);
        }

        public void Add(Director director)
        {
            _unitOfWork.Directors.Add(director);
        }

        public void Update(Director director)
        {
            _unitOfWork.Directors.Update(director);
        }

        public void Remove(Director director)
        {
            _unitOfWork.Directors.Remove(director);
        }

        public async Task CompleteAsync()
        {
            await _unitOfWork.CompleteAsync();
        }
    }
}
