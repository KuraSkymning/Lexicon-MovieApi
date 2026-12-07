using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ReviewsControllerV1ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReviewsControllerV1ReadOnlyTests(MovieApiApplicationFactory factory)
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
    }
}
