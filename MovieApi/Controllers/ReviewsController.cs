using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly MovieContext _context;
    public ReviewsController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Reviews?reviewerName=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReview(
        [FromQuery] string? reviewerName, [FromQuery] int page, [FromQuery] int size)
    {
        IQueryable<Review> result = _context.Review.AsNoTracking();

        if (reviewerName != null)
        {
            result = result.Where(r => r.ReviewerName == reviewerName);
        }

        result = result.OrderBy(m => m.Id);

        int total = await result.CountAsync();
        size = size < 1 ? 15 : Math.Min(size, 30);
        page = Math.Clamp(page, 1, 999999);
        if (page > 1)
        {
            result = result.Skip((page - 1) * size);
        }
        result = result.Take(size);
        HttpContext.Response.Headers.Link = MoviesController.GetLinkHeader(page, size, total, Request);

        return await result.Select(r => new ReviewDto()
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating,
            MovieId = r.MovieId
        }).ToListAsync();
    }

    // GET: api/movies/{movieId}/reviews
    [HttpGet("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int? movieId)
    {
        if (movieId == null)
        {
            return NotFound();
        }

        Movie? movie = await _context.Movie
            .AsNoTracking()
            .Include(m => m.Reviews)
            .Where(m => m.Id == movieId)
            .SingleOrDefaultAsync();
        if (movie == null)
        {
            return NotFound();
        }

        return movie.Reviews.Select(r => new ReviewDto()
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating,
            MovieId = r.MovieId
        }).ToList();
    }

    // GET: api/Reviews/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        Review? review = await _context.Review.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        return new ReviewDto()
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating,
            MovieId = review.MovieId
        };
    }

    // PUT: api/Reviews/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int? id, ReviewUpdateDto review)
    {
        if (id == null)
        {
            return BadRequest();
        }

        Review? r = await _context.Review.FindAsync(id);
        if (r == null)
        {
            return NotFound();
        }

        r.ReviewerName = review.ReviewerName;
        r.Comment = review.Comment;
        r.Rating = review.Rating;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int? movieId, ReviewCreateDto review)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        if (await _context.Movie.FindAsync(movieId) == null)
        {
            return NotFound();
        }

        Review r = new()
        {
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating,
            MovieId = (int)movieId
        };
        _context.Review.Add(r);
        await _context.SaveChangesAsync();

        ReviewDto reviewDto = new()
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating,
            MovieId = r.MovieId
        };
        return CreatedAtAction("GetReview", new { id = r.Id }, reviewDto);
    }

    // DELETE: api/Review/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int? id)
    {
        Review? review = await _context.Review.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        _context.Review.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
