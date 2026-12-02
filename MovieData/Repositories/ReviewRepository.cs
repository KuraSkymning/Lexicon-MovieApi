
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieContext _context;

        ReviewRepository(MovieContext context)
        {
            _context = context;
        }

        public async void Add(Review review)
        {
            _context.Review.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync(int id)
        {
            return (await _context.Review.FindAsync(id)) != null;
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _context.Review.ToListAsync();
        }

        public async Task<Review?> GetAsync(int id)
        {
            return await _context.Review.FindAsync(id);
        }

        public async void Remove(Review review)
        {
            _context.Review.Remove(review);
            await _context.SaveChangesAsync();
        }

        public async void Update(Review review)
        {
            _context.Update(review);
            await _context.SaveChangesAsync();
        }
    }
}
