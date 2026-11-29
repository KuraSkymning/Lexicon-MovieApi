using MovieApi.DTOs;
using System.Net;
using System.Text.Json;

namespace MovieApiTests
{
    public class MoviesControllerTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public MoviesControllerTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateDbContext();
        }

        [Fact]
        public async Task TestGetMovies()
        {
            HttpClient client = _factory.CreateClient();
            string url = "/api/movies";

            var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(15, body.Count);
            for (int i = 0; i < 15; i++)
            {
                Assert.Equal(i + 1, body[i].Id);
            }
        }

        [Theory]
        [InlineData(1, 5)]
        [InlineData(13, 13)]
        [InlineData(10, 25)]
        public async Task TestGetMoviesWithPageSize(int page, int size)
        {
            HttpClient client = _factory.CreateClient();
            string url = $"/api/movies?page={page}&size={size}";

            var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(size, body.Count);
            for (int i = 0; i < size; i++)
            {
                Assert.Equal((page - 1) * size + i + 1, body[i].Id);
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
            HttpClient client = _factory.CreateClient();
            string url = $"/api/movies?genre={genre}&year={year}&country={country}";

            var response = await client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Count >= 1 && body.Count <= 15);
            foreach (var m in body)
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
    }
}
