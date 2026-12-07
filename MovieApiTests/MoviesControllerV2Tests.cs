using MovieApi.Controllers;
using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class MoviesControllerV2ReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public MoviesControllerV2ReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetMoviesV2()
        {
            string url = "/api/v2/movies";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<MovieDto>? body = JsonSerializer.Deserialize<PagedResultDto<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            var data = body.Data;
            Assert.Equal(MoviesController.DefaultPageSize, data.Count);
            for (int i = 0; i < MoviesController.DefaultPageSize; i++)
            {
                Assert.Equal(i + 1, data[i].Id);
            }
        }

        [Theory]
        [InlineData(1, 5)]
        [InlineData(13, 13)]
        [InlineData(10, 25)]
        public async Task TestGetMoviesWithPageSize(int page, int size)
        {
            string url = $"/api/v2/movies?page={page}&pageSize={size}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<MovieDto>? body = JsonSerializer.Deserialize<PagedResultDto<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            var data = body.Data;
            Assert.Equal(size, data.Count);
            for (int i = 0; i < size; i++)
            {
                Assert.Equal((page - 1) * size + i + 1, data[i].Id);
            }
        }

        [Theory]
        [InlineData("comedy", "", "")]
        [InlineData("comedy", "1989", "")]
        [InlineData("action", "", "")]
        [InlineData("action", "1988", "")]
        [InlineData("thriller", "", "")]
        [InlineData("romance", "2001", "")]
        [InlineData("", "1978", "")]
        [InlineData("", "2004", "")]
        [InlineData("", "", "Sweden")]
        [InlineData("drama", "", "Sweden")]
        [InlineData("", "", "Spain")]
        [InlineData("", "", "Germany")]
        public async Task TestGetMoviesWithParams(string genre, string year, string country)
        {
            string url = $"/api/v2/movies?genre={genre}&year={year}&country={country}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<MovieDto>? body = JsonSerializer.Deserialize<PagedResultDto<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            var data = body.Data;
            Assert.True(data.Count >= 1 && data.Count <= MoviesController.DefaultPageSize);
            foreach (var m in data)
            {
                if (genre != "")
                {
                    Assert.True(m.Genres.Contains(genre));
                }
                if (year != "")
                {
                    Assert.Equal(year, m.Year.ToString());
                }
                if (country != "")
                {
                    Assert.Equal(country, m.Country);
                }
            }
        }

        [Theory]
        [InlineData("komedi", "", "", "")]
        [InlineData("comedy", "2222", "", "")]
        [InlineData("action", "", "Norway", "")]
        [InlineData("", "", "", "Norwegian")]
        [InlineData("", "", "Sverige", "")]
        [InlineData("", "", "Sweden", "Spanish")]
        [InlineData("musical", "", "Germany", "")]
        public async Task TestGetMoviesEmptySet(string genre, string year, string country, string language)
        {
            string url = $"/api/v2/movies?genre={genre}&year={year}&country={country}&language={language}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            PagedResultDto<MovieDto>? body = JsonSerializer.Deserialize<PagedResultDto<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Empty(body.Data);
        }
    }
}
