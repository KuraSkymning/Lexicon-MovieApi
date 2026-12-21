using MovieApi.Data;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class GenresControllerReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public GenresControllerReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetGenres()
        {
            string url = "/api/v2/genres";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<string>? body = JsonSerializer.Deserialize<List<string>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);

            MovieContext _context = _factory.CreateMovieContext();
            Assert.Equal(_context.Genre.Count(), body.Count);
            Assert.Equal(_context.Genre.Select(g => g.GenreName).Order(), body.Order());
        }
    }
}
