using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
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

    // GET: api/reviews?page=...&pageSize=...&reviewerName=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsV1(
        [FromQuery] string? reviewerName, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _reviewService.GetFiltered(page, pageSize, reviewerName);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.ToList();
    }

    // GET: api/reviews?page=...&pageSize=...&reviewerName=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<ReviewDto>>> GetReviewsV2(
        [FromQuery] string? reviewerName, [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _reviewService.GetFiltered(page, pageSize, reviewerName);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(result, page, pageSize, total);
    }

    // GET: api/movies/7/reviews
    [HttpGet("~/api/v{version:apiVersion}/movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int? movieId)
    {
        if (movieId == null)
        {
            return NotFound();
        }

        MovieDetailDto movie = await _movieService.GetDetails((int)movieId);

        return movie.Reviews.ToList();
    }

    // GET: api/reviews/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        return await _reviewService.Get(id);
    }

    // PUT: api/reviews/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int? id, ReviewUpdateDto review)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _reviewService.Update((int)id, review);

        return NoContent();
    }

    // POST: api/movies/7/reviews
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int? movieId, ReviewCreateDto review)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        ReviewDto dto = await _reviewService.Add((int)movieId, review);

        return CreatedAtAction("GetReview", new { id = dto.Id }, dto);
    }

    // DELETE: api/reviews/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _reviewService.Remove((int)id);

        return NoContent();
    }
}
