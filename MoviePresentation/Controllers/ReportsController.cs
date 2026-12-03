using Microsoft.AspNetCore.Mvc;
using MovieApi.DomainContracts;
using MovieApi.DTOs;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ReportsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/reports/movies/top-5-per-genre
    [HttpGet("movies/top-5-per-genre")]
    public async Task<ActionResult<IEnumerable<GenreWithMoviesDto>>> GetTop5()
    {
        return (await _unitOfWork.Reports.GetTop5MoviesPerGenre()).ToList();
    }

    // GET: api/reports/movies/average-ratings
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreWithRatingDto>>> GetAverageRatings()
    {
        return (await _unitOfWork.Reports.GetAverageRatingsPerGenre()).ToList();
    }

    // GET: /api/reports/movies/longest-per-country
    [HttpGet("movies/longest-per-country")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetLongestPerCountry()
    {
        return (await _unitOfWork.Reports.GetLongestMoviesPerCountry()).ToList();
    }

    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetWithMostReviews(
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? 15 : Math.Min(pageSize, 30);
        page = Math.Clamp(page, 1, 999999);

        var (result, total) = await _unitOfWork.Reports.GetMoviesWithMostReviews(page, pageSize);

        HttpContext.Response.Headers.Link = MoviesController.GetLinkHeader(page, pageSize, total, Request);

        return result.ToList();
    }

    // GET: /api/reports/actors/most-active
    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetMostActive(
        [FromQuery] int page, [FromQuery] int pageSize)
    {
        pageSize = pageSize < 1 ? 15 : Math.Min(pageSize, 30);
        page = Math.Clamp(page, 1, 999999);

        var (actors, total) = await _unitOfWork.Reports.GetMostActiveActors(page, pageSize);

        HttpContext.Response.Headers.Link = MoviesController.GetLinkHeader(page, pageSize, total, Request);

        return actors.ToList();
    }

    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<string>>> GetGenresPopular()
    {
        return (await _unitOfWork.Reports.GetGenresByPopularity()).ToList();
    }
}
