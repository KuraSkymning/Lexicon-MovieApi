using Microsoft.AspNetCore.Http;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<ReviewDto> reviews, int total)> GetFiltered(
            int page, int pageSize, string? reviewerName)
        {
            var (result, total) = await _unitOfWork.Reviews.GetFilteredAsync(page, pageSize, reviewerName);

            return (result.Select(r => new ReviewDto()
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating,
                MovieId = r.MovieId
            }).ToList(), total);
        }

        public async Task<ReviewDto> Get(int id)
        {
            Review? review = await _unitOfWork.Reviews.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta recension: {id}");

            return new ReviewDto()
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating,
                MovieId = review.MovieId
            };
        }

        public async Task<ReviewDto> Add(int movieId, ReviewCreateDto review)
        {

            Movie? movie = await _unitOfWork.Movies.GetDetailedAsync((int)movieId) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {movieId}");

            if (movie.Reviews.Count >= 10)
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Denna film har redan 10 recensioner. Det går inte att lägga till fler.");
            }
            else if (movie.Year < (DateTime.Now.Year - 20) && movie.Reviews.Count >= 5)
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Denna film är över 20 år och har redan 5 recensioner. Det går inte att lägga till fler.");
            }

            Review r = new()
            {
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating,
                MovieId = (int)movieId
            };

            _unitOfWork.Reviews.Add(r);

            await _unitOfWork.CompleteAsync();

            return new ReviewDto()
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating,
                MovieId = r.MovieId
            };
        }

        public async Task Update(int id, ReviewUpdateDto review)
        {
            Review r = await _unitOfWork.Reviews.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta recension: {id}");

            r.ReviewerName = review.ReviewerName;
            r.Comment = review.Comment;
            r.Rating = review.Rating;

            await _unitOfWork.CompleteAsync();
        }

        public async Task Remove(int id)
        {
            Review review = await _unitOfWork.Reviews.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta recension: {id}");

            _unitOfWork.Reviews.Remove(review);

            await _unitOfWork.CompleteAsync();
        }
    }
}
