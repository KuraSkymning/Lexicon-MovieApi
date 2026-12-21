using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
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
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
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

    public class ReviewsControllerTests : IClassFixture<MovieApiApplicationFactory>, IAsyncLifetime
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReviewsControllerTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
        }

        public async ValueTask InitializeAsync()
        {
            await _factory.CreateIdentityContext();
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        private async Task<string> LoginAdmin()
        {
            HttpClient client = _factory.CreateClient();
            LoginDto login = new() { Username = "admin", Password = "Password1" };
            var res = await client.PostAsJsonAsync("/api/v2/auth/login", login);
            return (await res.Content.ReadFromJsonAsync<TokenDto>())!.Token!;
        }

        [Theory]
        [InlineData(13)]
        [InlineData(135)]
        public async Task TestPostReview(int movieId)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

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

            MovieContext movieContext = _factory.CreateMovieContext();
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
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int movieId = 1234;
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
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int movieId = 130;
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

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Reviews)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.Equal(10, movie.Reviews.Count);
        }

        [Fact]
        public async Task TestPostReviewTooManyOver20()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int movieId = 1;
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

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Reviews)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.Equal(5, movie.Reviews.Count);
        }

        [Fact]
        public async Task TestPutReview()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int reviewId = 44;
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

            MovieContext movieContext = _factory.CreateMovieContext();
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
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"/api/v2/reviews/{id}";

            var response = await client.DeleteAsync(url, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Review? r = movieContext.Review.Find(id);
            Assert.Null(r);
        }
    }
}
