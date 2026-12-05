using Microsoft.AspNetCore.Mvc;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;
    private readonly IMovieService _movieService;

    public ReviewsController(IServiceManager serviceManager)
    {
        _reviewService = serviceManager.ReviewService;
        _movieService = serviceManager.MovieService;
    }

    // GET: api/Reviews?reviewerName=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(
        [FromQuery] string? reviewerName, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _reviewService.GetFilteredAsync(page, pageSize, reviewerName);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.Select(r => new ReviewDto()
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating,
            MovieId = r.MovieId
        }).ToList();
    }

    // GET: api/movies/{movieId}/reviews
    [HttpGet("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int? movieId)
    {
        if (movieId == null)
        {
            return NotFound();
        }

        Movie? movie = await _movieService.MustGetDetailedAsync((int)movieId);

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
        Review? review = await _reviewService.MustGetAsync(id);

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

        Review? r = await _reviewService.MustGetAsync((int)id);

        if (r == null)
        {
            return NotFound();
        }

        r.ReviewerName = review.ReviewerName;
        r.Comment = review.Comment;
        r.Rating = review.Rating;

        await _reviewService.CompleteAsync();

        return NoContent();
    }

    // POST: api/movies/{movieId}/reviews
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int? movieId, ReviewCreateDto review)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        if (!await _movieService.AnyAsync((int)movieId))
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

        _reviewService.Add(r);

        await _reviewService.CompleteAsync();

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
        if (id == null)
        {
            return BadRequest();
        }

        Review? review = await _reviewService.MustGetAsync((int)id);

        if (review == null)
        {
            return NotFound();
        }

        _reviewService.Remove(review);

        await _reviewService.CompleteAsync();

        return NoContent();
    }
}
