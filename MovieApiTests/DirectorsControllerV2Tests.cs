using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class DirectorsControllerV2ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public DirectorsControllerV2ReadOnlyTests(MovieApiApplicationFactory factory)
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
            string url = "/api/v2/directors";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<DirectorDto>? body = JsonSerializer.Deserialize<PagedResultDto<DirectorDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            var data = body.Data;
            Assert.Equal(pageSize, data.Count);
            for (int i = 0; i < pageSize; i++)
            {
                Assert.Equal((page - 1) * pageSize + i + 1, data[i].Id);
                Assert.True(data[i].Movies.Count > 0);
            }
        }
    }
}
