using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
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

    /// <summary>
    /// Hämtar en lista med recensioner.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <param name="reviewerName">Filtrera recensioner efter recensentens namn.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/reviews?page=...&pageSize=...&reviewerName=...
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsV1(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? reviewerName)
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

    /// <summary>
    /// Hämtar en lista med recensioner.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <param name="reviewerName">Filtrera recensioner efter recensentens namn.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/reviews?page=...&pageSize=...&reviewerName=...
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<ReviewDto>>> GetReviewsV2(
        [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? reviewerName)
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

    /// <summary>
    /// Hämtar en lista med recensioner för en viss film.
    /// </summary>
    /// <param name="movieId">Id för filmen.</param>
    /// <response code="200">Listan har hämtats.</response>
    /// <response code="400">Inget id angavs.</response>
    /// <response code="404">Filmen finns inte.</response>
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

    /// <summary>
    /// Hämtar en recension.
    /// </summary>
    /// <param name="id">Id för recensionen.</param>
    /// <response code="200">Recensionen har hämtats.</response>
    /// <response code="404">Det finns ingen recension med angivet id.</response>
    // GET: api/reviews/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        return await _reviewService.Get(id);
    }

    /// <summary>
    /// Uppdaterar en recension.
    /// </summary>
    /// <param name="id">Id för recensionen.</param>
    /// <param name="review">Uppdaterad information om recensionen.</param>
    /// <response code="204">Recensionen har uppdaterats.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen recension med angivet id.</response>
    // PUT: api/reviews/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PutReview(int? id, ReviewUpdateDto review)
    {
        if (id == null)
        {
            return BadRequest();
        }

        await _reviewService.Update((int)id, review);

        return NoContent();
    }

    /// <summary>
    /// Lägger till en ny recension för en film.
    /// </summary>
    /// <param name="movieId">Id för filmen.</param>
    /// <param name="review">Information om recensionen.</param>
    /// <response code="204">Recensionen har skapats.</response>
    /// <response code="400">Felaktig indata.</response>
    /// <response code="404">Det finns ingen film med angivet id.</response>
    // POST: api/movies/7/reviews
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/reviews")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ReviewDto>> PostReview(int? movieId, ReviewCreateDto review)
    {
        if (movieId == null)
        {
            return BadRequest();
        }

        ReviewDto dto = await _reviewService.Add((int)movieId, review);

        return CreatedAtAction("GetReview", new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Tar bort en recension.
    /// </summary>
    /// <param name="id">Id för recensionen.</param>
    /// <response code="204">Recensionen har tagits bort.</response>
    /// <response code="400">Inget id angivet.</response>
    /// <response code="404">Det finns ingen recension med angivet id.</response>
    // DELETE: api/reviews/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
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
