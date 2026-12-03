using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IReviewRepository
    {
        Task<(IEnumerable<Review> reviews, int total)> GetFilteredAsync(
            int page, int pageSize, string? reviewerName);
        Task<Review?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);
    }
}
