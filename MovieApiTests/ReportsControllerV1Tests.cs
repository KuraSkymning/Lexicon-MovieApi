using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ReportsControllerV1ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReportsControllerV1ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestWithMostReviews()
        {
            string url = "/api/v1/reports/movies/with-most-reviews";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateMovieContext();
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
            string url = "/api/v1/reports/actors/most-active";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<ActorDto>? body = JsonSerializer.Deserialize<List<ActorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateMovieContext();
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
    }
}
