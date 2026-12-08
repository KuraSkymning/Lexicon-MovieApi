using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class ReviewsControllerV2ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReviewsControllerV2ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetReviews()
        {
            int page = 1;
            int pageSize = MoviesController.DefaultPageSize;
            string url = "/api/v2/reviews";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<ReviewDto>? body = JsonSerializer.Deserialize<PagedResultDto<ReviewDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            var data = body.Data;
            Assert.Equal(pageSize, data.Count);
            for (int i = 0; i < pageSize; i++)
            {
                Assert.Equal((page - 1) * pageSize + i + 1, data[i].Id);
            }
        }

        [Theory]
        [InlineData("Reviewer 1")]
        [InlineData("Reviewer 10")]
        public async Task TestGetReviewsByReviewer(string reviewerName)
        {
            int page = 1;
            int pageSize = MoviesController.DefaultPageSize;
            string url = $"/api/v2/reviews?reviewerName={reviewerName}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<ReviewDto>? body = JsonSerializer.Deserialize<PagedResultDto<ReviewDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Data.Count > 0);
            foreach (ReviewDto review in body.Data)
            {
                Assert.Equal(reviewerName, review.ReviewerName);
            }
        }
    }
}
