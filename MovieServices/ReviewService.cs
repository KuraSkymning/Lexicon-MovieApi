using MovieApi.DomainContracts;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<Review> reviews, int total)> GetFilteredAsync(
            int page, int pageSize, string? reviewerName)
        {
            return await _unitOfWork.Reviews.GetFilteredAsync(page, pageSize, reviewerName);
        }

        public async Task<Review?> GetAsync(int id)
        {
            return await _unitOfWork.Reviews.GetAsync(id);
        }

        public void Add(Review review)
        {
            _unitOfWork.Reviews.Add(review);
        }

        public void Remove(Review review)
        {
            _unitOfWork.Reviews.Remove(review);
        }

        public async Task CompleteAsync()
        {
            await _unitOfWork.CompleteAsync();
        }
    }
}
