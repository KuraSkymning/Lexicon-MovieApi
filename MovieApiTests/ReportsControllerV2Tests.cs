using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ReportsControllerV2ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReportsControllerV2ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestWithMostReviews()
        {
            string url = "/api/v2/reports/movies/with-most-reviews";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<MovieDto>? body = JsonSerializer.Deserialize<PagedResultDto<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateMovieContext();
            int n = 99999;
            foreach (MovieDto movie in body.Data)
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
            PagedResultDto<ActorDto>? body = JsonSerializer.Deserialize<PagedResultDto<ActorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext context = _factory.CreateMovieContext();
            int n = 99999;
            foreach (ActorDto actor in body.Data)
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
