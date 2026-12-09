using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.DTOs;
using MovieApi.ServiceContracts;

namespace MovieApi.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IServiceManager serviceManager)
    {
        _reportService = serviceManager.ReportService;
    }

    /// <summary>
    /// Hämtar en lista över de 5 högst betygsatta filmerna per genre.
    /// </summary>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/reports/movies/top-5-per-genre
    [HttpGet("movies/top-5-per-genre")]
    public async Task<ActionResult<IEnumerable<GenreWithMoviesDto>>> GetTop5()
    {
        return (await _reportService.GetTop5MoviesPerGenre()).ToList();
    }


    /// <summary>
    /// Hämtar en lista över genomsnittsbetyg per genre.
    /// </summary>
    /// <response code="200">Listan har hämtats.</response>
    // GET: api/reports/movies/average-ratings
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreWithRatingDto>>> GetAverageRatings()
    {
        return (await _reportService.GetAverageRatingsPerGenre()).ToList();
    }

    /// <summary>
    /// Hämtar en lista över den längsta filmen per land.
    /// </summary>
    /// <response code="200">Listan har hämtats.</response>
    // GET: /api/reports/movies/longest-per-country
    [HttpGet("movies/longest-per-country")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetLongestPerCountry()
    {
        return (await _reportService.GetLongestMoviesPerCountry()).ToList();
    }

    /// <summary>
    /// Hämtar en lista över filmer sorterat efter hur många recensioner de har.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: /api/reports/movies/with-most-reviews?page=...&pageSize=...
    [HttpGet("movies/with-most-reviews")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetWithMostReviewsV1(
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _reportService.GetMoviesWithMostReviews(page, pageSize);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return result.ToList();
    }

    /// <summary>
    /// Hämtar en lista över filmer sorterat efter hur många recensioner de har.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: /api/reports/movies/with-most-reviews?page=...&pageSize=...
    [HttpGet("movies/with-most-reviews")]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<MovieDto>>> GetWithMostReviewsV2(
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _reportService.GetMoviesWithMostReviews(page, pageSize);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(result, page, pageSize, total);
    }

    /// <summary>
    /// Hämtar en lista över skådespelare sorterat efter hur många filmer de har varit med i.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: /api/reports/actors/most-active?page=...&pageSize=...
    [HttpGet("actors/most-active")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetMostActiveV1(
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (actors, total) = await _reportService.GetMostActiveActors(page, pageSize);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return actors.ToList();
    }

    /// <summary>
    /// Hämtar en lista över skådespelare sorterat efter hur många filmer de har varit med i.
    /// </summary>
    /// <param name="page">Sida.</param>
    /// <param name="pageSize">Sidstorlek.</param>
    /// <response code="200">Listan har hämtats.</response>
    // GET: /api/reports/actors/most-active?page=...&pageSize=...
    [HttpGet("actors/most-active")]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResultDto<ActorDto>>> GetMostActiveV2(
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? MoviesController.DefaultPageSize :
            Math.Min(pageSize, MoviesController.MaxPageSize);
        page = Math.Clamp(page, 1, 999999);

        var (actors, total) = await _reportService.GetMostActiveActors(page, pageSize);

        HttpContext.Response.Headers.Link =
            MoviesController.GetLinkHeader(page, pageSize, total, Request);
        HttpContext.Response.Headers["X-Pagination"] =
            MoviesController.GetPaginationHeader(page, pageSize, total);

        return MoviesController.ToPagedResult(actors, page, pageSize, total);
    }

    /// <summary>
    /// Hämtar en lista över genrer sorterat efter hur många filmer som tillhör genren.
    /// </summary>
    /// <response code="200">Listan har hämtats.</response>
    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<string>>> GetGenresPopular()
    {
        return (await _reportService.GetGenresByPopularity()).ToList();
    }
}
