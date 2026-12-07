using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ReportsControllerReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReportsControllerReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
            _client = _factory.CreateClient();
        }

        [Fact(Skip = "GetTop5() fungerar inte med SQLite")]
        public async Task TestGetTop5()
        {
            string url = "/api/v2/reports/movies/top-5-per-genre";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<GenreWithMoviesDto>? body = JsonSerializer.Deserialize<List<GenreWithMoviesDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext _context = _factory.CreateDbContext();
            Assert.Equal(_context.Genre.Count(), body.Count);

            foreach (GenreWithMoviesDto genre in body)
            {
                Assert.True(genre.Movies.Count > 0);
                Assert.True(genre.Movies.Count <= 5);
            }
        }

        [Fact]
        public async Task TestAverageRatings()
        {
            string url = "/api/v2/reports/movies/average-ratings";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<GenreWithRatingDto>? body = JsonSerializer.Deserialize<List<GenreWithRatingDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext _context = _factory.CreateDbContext();
            Assert.Equal(_context.Genre.Count(), body.Count);
            
            foreach (GenreWithRatingDto genre in body)
            {
                Assert.True(genre.AverageRating >= 1);
                Assert.True(genre.AverageRating <= 5);

                var movies = _context.Movie.AsNoTracking()
                    .Where(m => m.Genres.Where(g => g.GenreName == genre.Genre).Any());
                Assert.True(movies.Any());
                var avg = movies.SelectMany(m => m.Reviews).Average(r => r.Rating);
                Assert.True(Math.Abs(genre.AverageRating - avg) < 0.01);
            }
        }

        [Fact]
        public async Task TestLongestPerCountry()
        {
            string url = "/api/v2/reports/movies/longest-per-country";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateDbContext();
            foreach (MovieDto movie in body)
            {
                Country country = context.Country
                    .Include(c => c.Movies)
                    .First(c => c.CountryName == movie.Country);
                Assert.True(country.Movies.Count > 0);
                foreach (Movie m in country.Movies)
                {
                    Assert.True(movie.Duration >= m.Duration);
                }
            }
        }

        [Fact]
        public async Task TestWithMostReviews()
        {
            string url = "/api/v2/reports/movies/with-most-reviews";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateDbContext();
            int n = 99999;
            foreach (MovieDto movie in body)
            {
                Movie m = context.Movie
                    .Include(c => c.Reviews)
                    .First(m => m.Id == movie.Id);
                Assert.True(m.Reviews.Count > 0);
                Assert.True(m.Reviews.Count <= n);
                n = m.Reviews.Count;
            }
        }

        [Fact]
        public async Task TestMostActive()
        {
            string url = "/api/v2/reports/actors/most-active";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<ActorDto>? body = JsonSerializer.Deserialize<List<ActorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateDbContext();
            int n = 99999;
            foreach (ActorDto actor in body)
            {
                Actor m = context.Actor
                    .Include(a => a.Movies)
                    .First(a => a.Id == actor.Id);
                Assert.True(m.Movies.Count > 0);
                Assert.True(m.Movies.Count <= n);
                n = m.Movies.Count;
            }
        }

        [Fact]
        public async Task TestPopular()
        {
            string url = "/api/v2/reports/genres/popular";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<string>? body = JsonSerializer.Deserialize<List<string>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateDbContext();
            int n = 99999;
            foreach (string genre in body)
            {
                Genre g = context.Genre
                    .Include(g => g.Movies)
                    .First(g => g.Id == g.Id);
                Assert.True(g.Movies.Count > 0);
                Assert.True(g.Movies.Count <= n);
                n = g.Movies.Count;
            }
        }
    }
}
