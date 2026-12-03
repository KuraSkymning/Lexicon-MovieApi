
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieContext _context;

        public ReviewRepository(MovieContext context)
        {
            _context = context;
        }

        public async void Add(Review review)
        {
            _context.Review.Add(review);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return (await _context.Review.FindAsync(id)) != null;
        }

        public async Task<(IEnumerable<Review> reviews, int total)> GetFilteredAsync(
            int page, int pageSize, string? reviewerName)
        {
            IQueryable<Review> reviews = _context.Review.AsNoTracking();

            if (reviewerName != null)
            {
                reviews = reviews.Where(r => r.ReviewerName == reviewerName);
            }

            reviews = reviews.OrderBy(m => m.Id);

            int total = await reviews.CountAsync();
            if (page > 1)
            {
                reviews = reviews.Skip((page - 1) * pageSize);
            }
            var result = await reviews.Take(pageSize).ToListAsync();

            return (reviews: result, total);
        }

        public async Task<Review?> GetAsync(int id)
        {
            return await _context.Review.FindAsync(id);
        }

        public async void Remove(Review review)
        {
            _context.Review.Remove(review);
        }

        public async void Update(Review review)
        {
            _context.Review.Update(review);
        }
    }
}
