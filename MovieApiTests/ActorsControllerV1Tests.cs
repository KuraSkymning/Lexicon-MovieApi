using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ActorsControllerV1ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ActorsControllerV1ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetActors()
        {
            string url = "/api/v1/actors";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<ActorDto>? body = JsonSerializer.Deserialize<List<ActorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(MoviesController.DefaultPageSize, body.Count);
            for (int i = 0; i < MoviesController.DefaultPageSize; i++)
            {
                Assert.Equal(i + 1, body[i].Id);
            }
        }
    }
}
