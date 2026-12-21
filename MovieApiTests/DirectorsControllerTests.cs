using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MovieApiTests
{
    public class DirectorsControllerReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public DirectorsControllerReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Theory]
        [InlineData(3)]
        [InlineData(33)]
        public async Task TestGetDirector(int id)
        {
            string url = $"/api/v2/directors/{id}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            DirectorDto? body = JsonSerializer.Deserialize<DirectorDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(id, body.Id);
        }

        [Theory]
        [InlineData(3333)]
        public async Task TestGetDirectorUnknown(int id)
        {
            string url = $"/api/v2/directors/{id}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }
    }

    public class DirectorsControllerTests : IClassFixture<MovieApiApplicationFactory>, IAsyncLifetime
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public DirectorsControllerTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
        }

        public async ValueTask InitializeAsync()
        {
            await _factory.CreateIdentityContext();
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        private async Task<string> LoginAdmin()
        {
            HttpClient client = _factory.CreateClient();
            LoginDto login = new() { Username = "admin", Password = "Password1" };
            var res = await client.PostAsJsonAsync("/api/v2/auth/login", login);
            return (await res.Content.ReadFromJsonAsync<TokenDto>())!.Token!;
        }

        [Fact]
        public async Task TestPostDirector()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/directors";
            DirectorCreateDto director = new()
            {
                Name = "Abc Def",
                BirthYear = 1950
            };
            var content = new StringContent(JsonSerializer.Serialize(director));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ActorDto? body = JsonSerializer.Deserialize<ActorDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(director.Name, body.Name);
            Assert.Equal(director.BirthYear, body.BirthYear);

            MovieContext movieContext = _factory.CreateMovieContext();
            Director? dir = movieContext.Director.AsNoTracking()
                .FirstOrDefault(m => m.Id == body.Id);
            Assert.NotNull(dir);
            Assert.Equal(director.Name, dir.Name);
            Assert.Equal(director.BirthYear, dir.BirthYear);
        }

        [Fact]
        public async Task TestPutDirector()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/directors/123";
            DirectorUpdateDto director = new()
            {
                Name = "Abc Def",
                BirthYear = 2000
            };
            var content = new StringContent(JsonSerializer.Serialize(director));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Director? dir = movieContext.Director.AsNoTracking()
                .FirstOrDefault(m => m.Id == 123);
            Assert.NotNull(dir);
            Assert.Equal(director.Name, dir.Name);
            Assert.Equal(director.BirthYear, dir.BirthYear);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(11)]
        [InlineData(111)]
        public async Task TestDeleteDirector(int id)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"/api/v2/directors/{id}";

            var response = await client.DeleteAsync(url, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Director? m = movieContext.Director.Find(id);
            Assert.Null(m);
        }

        [Theory]
        [InlineData(10, 100)]
        [InlineData(50, 50)]
        [InlineData(100, 10)]
        public async Task TestPostMovieDirector(int movieId, int directorId)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"api/v2/movies/{movieId}/directors/{directorId}";
            var content = new StringContent("");
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Director)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
        }
    }
}
