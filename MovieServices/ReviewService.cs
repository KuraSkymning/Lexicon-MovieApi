using MovieApi.DomainContracts;
using MovieApi.Models;
using MovieApi.ServiceContracts;
using Microsoft.AspNetCore.Http;

namespace MovieApi.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<(IEnumerable<Review> reviews, int total)> GetFilteredAsync(
            int page, int pageSize, string? reviewerName)
        {
            return _unitOfWork.Reviews.GetFilteredAsync(page, pageSize, reviewerName);
        }

        public async Task<Review?> MustGetAsync(int id)
        {
            return await _unitOfWork.Reviews.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta recension: {id}");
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
