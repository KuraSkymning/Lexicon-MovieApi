using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Controllers;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MovieApiTests
{
    public class ReviewsControllerReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReviewsControllerReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetReviews()
        {
            string url = "/api/v2/reviews";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<ReviewDto>? body = JsonSerializer.Deserialize<List<ReviewDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(MoviesController.DefaultPageSize, body.Count);
            for (int i = 0; i < MoviesController.DefaultPageSize; i++)
            {
                Assert.Equal(i + 1, body[i].Id);
            }
        }

        [Theory]
        [InlineData("Reviewer 1")]
        [InlineData("Reviewer 10")]
        public async Task TestGetReviewsByReviewer(string reviewerName)
        {
            string url = $"/api/v2/reviews?reviewerName={reviewerName}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<ReviewDto>? body = JsonSerializer.Deserialize<List<ReviewDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Count > 0);
            foreach (ReviewDto review in body)
            {
                Assert.Equal(reviewerName, review.ReviewerName);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(77)]
        public async Task TestGetReviewsByMovie(int movieId)
        {
            string url = $"/api/v2/movies/{movieId}/reviews";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<ReviewDto>? body = JsonSerializer.Deserialize<List<ReviewDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Count > 0);
            foreach (ReviewDto review in body)
            {
                Assert.Equal(movieId, review.MovieId);
            }
        }
    }

    public class ReviewsControllerTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReviewsControllerTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
        }

        [Theory]
        [InlineData(13)]
        [InlineData(135)]
        public async Task TestPostReview(int movieId)
        {
            HttpClient client = _factory.CreateClient();
            string url = $"api/v2/movies/{movieId}/reviews";
            ReviewCreateDto review = new()
            {
                ReviewerName = "Abc Def",
                Comment = "Bla bla bla...",
                Rating = 3,
            };
            var content = new StringContent(JsonSerializer.Serialize(review));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ReviewDto? body = JsonSerializer.Deserialize<ReviewDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(review.ReviewerName, body.ReviewerName);
            Assert.Equal(review.Comment, body.Comment);
            Assert.Equal(review.Rating, body.Rating);

            MovieContext movieContext = _factory.CreateDbContext();
            Review? r = movieContext.Review.AsNoTracking()
                .FirstOrDefault(m => m.Id == body.Id);
            Assert.NotNull(r);
            Assert.Equal(review.ReviewerName, r.ReviewerName);
            Assert.Equal(review.Comment, r.Comment);
            Assert.Equal(review.Rating, r.Rating);
        }

        [Fact]
        public async Task TestPostReviewUnknownMovie()
        {
            int movieId = 1234;
            HttpClient client = _factory.CreateClient();
            string url = $"api/v2/movies/{movieId}/reviews";
            ReviewCreateDto review = new()
            {
                ReviewerName = "Abc Def",
                Comment = "Bla bla bla...",
                Rating = 3,
            };

            var content = new StringContent(JsonSerializer.Serialize(review));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response!.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(body.Status, (int)response.StatusCode);
        }

        [Fact]
        public async Task TestPostReviewTooMany()
        {
            int movieId = 130;
            HttpClient client = _factory.CreateClient();
            string url = $"api/v2/movies/{movieId}/reviews";
            ReviewCreateDto review = new()
            {
                ReviewerName = "Abc Def",
                Comment = "Bla bla bla...",
                Rating = 3,
            };

            HttpResponseMessage? response = null;
            for (int i = 0; i < 11; i++)
            {
                var content = new StringContent(JsonSerializer.Serialize(review));
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);
            }

            var s = await response!.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(body.Status, (int)response.StatusCode);

            MovieContext movieContext = _factory.CreateDbContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Reviews)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.Equal(10, movie.Reviews.Count);
        }

        [Fact]
        public async Task TestPostReviewTooManyOver20()
        {
            int movieId = 1;
            HttpClient client = _factory.CreateClient();
            string url = $"api/v2/movies/{movieId}/reviews";
            ReviewCreateDto review = new()
            {
                ReviewerName = "Abc Def",
                Comment = "Bla bla bla...",
                Rating = 3,
            };

            HttpResponseMessage? response = null;
            for (int i = 0; i < 6; i++)
            {
                var content = new StringContent(JsonSerializer.Serialize(review));
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);
            }

            var s = await response!.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(body.Status, (int)response.StatusCode);

            MovieContext movieContext = _factory.CreateDbContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Reviews)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.Equal(5, movie.Reviews.Count);
        }

        [Fact]
        public async Task TestPutReview()
        {
            int reviewId = 44;
            HttpClient client = _factory.CreateClient();
            string url = $"/api/v2/reviews/{reviewId}";
            ReviewUpdateDto review = new()
            {
                ReviewerName = "Xyz Def",
                Comment = "Blah blah blah...",
                Rating = 2
            };
            var content = new StringContent(JsonSerializer.Serialize(review));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateDbContext();
            Review? r = movieContext.Review.AsNoTracking()
                .FirstOrDefault(m => m.Id == reviewId);
            Assert.NotNull(r);
            Assert.Equal(review.ReviewerName, r.ReviewerName);
            Assert.Equal(review.Comment, r.Comment);
            Assert.Equal(review.Rating, r.Rating);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(11)]
        [InlineData(111)]
        public async Task TestDeleteReview(int id)
        {
            HttpClient client = _factory.CreateClient();
            string url = $"/api/v2/reviews/{id}";

            var response = await client.DeleteAsync(url, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateDbContext();
            Review? r = movieContext.Review.Find(id);
            Assert.Null(r);
        }
    }
}
