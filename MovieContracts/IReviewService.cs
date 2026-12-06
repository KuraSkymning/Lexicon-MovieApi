using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IReviewService
    {
        Task<(IEnumerable<ReviewDto> reviews, int total)> GetFiltered(
            int page, int pageSize, string? reviewerName);
        Task<ReviewDto> Get(int id);
        Task<ReviewDto> Add(int movieId, ReviewCreateDto review);
        void Update(int id, ReviewUpdateDto review);
        void Remove(int id);
    }
}
