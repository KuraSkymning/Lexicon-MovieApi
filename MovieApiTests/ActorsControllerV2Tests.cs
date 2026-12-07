using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Drawing;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ActorsControllerV2ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ActorsControllerV2ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetActors()
        {
            string url = "/api/v2/actors";
            int page = 1;
            int size = MoviesController.DefaultPageSize;

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<ActorDto>? body = JsonSerializer.Deserialize<PagedResultDto<ActorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            var data = body.Data;
            Assert.Equal(size, data.Count);
            for (int i = 0; i < size; i++)
            {
                Assert.Equal((page - 1) * size + i + 1, data[i].Id);
            }
        }
    }
}
