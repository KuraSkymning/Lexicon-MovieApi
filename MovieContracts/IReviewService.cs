using MovieApi.Models;

namespace MovieApi.ServiceContracts
{
    public interface IReviewService
    {
        Task<(IEnumerable<Review> reviews, int total)> GetFilteredAsync(
            int page, int pageSize, string? reviewerName);
        Task<Review?> GetAsync(int id);
        void Add(Review review);
        void Remove(Review review);
        Task CompleteAsync();
    }
}
