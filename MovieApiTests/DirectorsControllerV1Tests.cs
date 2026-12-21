using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class DirectorsControllerV1ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public DirectorsControllerV1ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetDirectors()
        {
            int page = 1;
            int pageSize = MoviesController.DefaultPageSize;
            string url = "/api/v1/directors";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<DirectorDto>? body = JsonSerializer.Deserialize<List<DirectorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(pageSize, body.Count);
            for (int i = 0; i < pageSize; i++)
            {
                Assert.Equal((page - 1) * pageSize + i + 1, body[i].Id);
                Assert.True(body[i].Movies.Count > 0);
            }
        }
    }
}
