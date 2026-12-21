using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MovieApiTests
{
    public class MoviesControllerReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public MoviesControllerReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Theory]
        [InlineData(2)]
        [InlineData(222)]
        public async Task TestGetMovie(int id)
        {
            string url = $"/api/v2/movies/{id}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            MovieDto? body = JsonSerializer.Deserialize<MovieDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(id, body.Id);
        }

        [Theory]
        [InlineData(3333)]
        public async Task TestGetMovieUnknown(int id)
        {
            string url = $"/api/v2/movies/{id}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }

        [Theory]
        [InlineData(3333)]
        public async Task TestGetMovieDetailsUnknown(int id)
        {
            string url = $"/api/v2/movies/{id}/details";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }
    }

    public class MoviesControllerTests : IClassFixture<MovieApiApplicationFactory>, IAsyncLifetime
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public MoviesControllerTests(MovieApiApplicationFactory factory)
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
        public async Task TestPostMovie()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "Abc 1",
                Year = 2026,
                Duration = 99,
                Genres = ["drama"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 10000
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            MovieDto? body = JsonSerializer.Deserialize<MovieDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(movie.Title, body.Title);
            Assert.Equal(movie.Year, body.Year);
            Assert.Equal(movie.Duration, body.Duration);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? m = movieContext.Movie.AsNoTracking()
                .Include(m => m.Details)
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .FirstOrDefault(m => m.Id == body.Id);
            Assert.NotNull(m);
            Assert.Equal(movie.Title, m.Title);
            Assert.Equal(movie.Year, m.Year);
            Assert.Equal(movie.Duration, m.Duration);
            Assert.Equal(movie.Genres, [.. m.Genres.Select(g => g.GenreName)]);
            Assert.Equal(movie.Country, m.Country?.CountryName);
            Assert.Equal(movie.Synopsis, m.Details?.Synopsis);
            Assert.Equal(movie.Language, m.Details?.Language);
            Assert.Equal(movie.Budget, m.Details?.Budget);
        }

        [Fact]
        public async Task TestPostMovieWithUnknownCountry()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "Abc 99",
                Year = 2023,
                Duration = 79,
                Genres = ["drama"],
                Country = "Atlantis",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 1000
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            MovieDto? body = JsonSerializer.Deserialize<MovieDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(movie.Title, body.Title);
            Assert.Equal(movie.Year, body.Year);
            Assert.Equal(movie.Duration, body.Duration);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? m = movieContext.Movie.AsNoTracking()
                .Include(m => m.Details)
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .FirstOrDefault(m => m.Id == body.Id);
            Assert.NotNull(m);
            Assert.Equal(movie.Title, m.Title);
            Assert.Equal(movie.Year, m.Year);
            Assert.Equal(movie.Duration, m.Duration);
            Assert.Equal(movie.Genres, [.. m.Genres.Select(g => g.GenreName)]);
            Assert.Equal(movie.Country, m.Country?.CountryName);
            Assert.Equal(movie.Synopsis, m.Details?.Synopsis);
            Assert.Equal(movie.Language, m.Details?.Language);
            Assert.Equal(movie.Budget, m.Details?.Budget);
        }

        [Fact]
        public async Task TestPostMovieWithOkBudget()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "Abc 4",
                Year = 2026,
                Duration = 99,
                Genres = ["documentary"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 1000000
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            MovieDto? body = JsonSerializer.Deserialize<MovieDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(movie.Title, body.Title);
            Assert.Equal(movie.Year, body.Year);
            Assert.Equal(movie.Duration, body.Duration);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? m = movieContext.Movie.AsNoTracking()
                .Include(m => m.Details)
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .FirstOrDefault(m => m.Id == body.Id);
            Assert.NotNull(m);
            Assert.Equal(movie.Title, m.Title);
            Assert.Equal(movie.Year, m.Year);
            Assert.Equal(movie.Duration, m.Duration);
            Assert.Equal(movie.Genres, [.. m.Genres.Select(g => g.GenreName)]);
            Assert.Equal(movie.Country, m.Country?.CountryName);
            Assert.Equal(movie.Synopsis, m.Details?.Synopsis);
            Assert.Equal(movie.Language, m.Details?.Language);
            Assert.Equal(movie.Budget, m.Details?.Budget);
        }

        [Fact]
        public async Task TestPostMovieWithUnknownGenre()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "Abc 2",
                Year = 2026,
                Duration = 99,
                Genres = ["qwerty"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = -1
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task TestPostMovieWithNegativeBudget()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "Abc 3",
                Year = 2026,
                Duration = 99,
                Genres = ["action"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = -1
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            //Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }

        [Fact]
        public async Task TestPostMovieWithTooBigBudget()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "Abc 5",
                Year = 2026,
                Duration = 99,
                Genres = ["documentary"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 1000001
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }

        [Fact]
        public async Task TestPostMovieWithDuplicateTitle()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies";
            MovieCreateDto movie = new()
            {
                Title = "M",
                Year = 2026,
                Duration = 99,
                Genres = ["documentary"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 10000
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }

        [Fact]
        public async Task TestPutMovie()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int movieId = 70;
            string url = $"/api/v2/movies/{movieId}";
            MovieUpdateDto movie = new()
            {
                Title = "Joker",
                Year = 2026,
                Duration = 99,
                Genres = ["drama"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 10000
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? m = movieContext.Movie.AsNoTracking()
                .Include(m => m.Details)
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(m);
            Assert.Equal(movie.Title, m.Title);
            Assert.Equal(movie.Year, m.Year);
            Assert.Equal(movie.Duration, m.Duration);
            Assert.Equal(movie.Genres, [.. m.Genres.Select(g => g.GenreName)]);
            Assert.Equal(movie.Country, m.Country?.CountryName);
            Assert.Equal(movie.Synopsis, m.Details?.Synopsis);
            Assert.Equal(movie.Language, m.Details?.Language);
            Assert.Equal(movie.Budget, m.Details?.Budget);
        }

        [Fact]
        public async Task TestPutMovieFailUnknownGenre()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies/99";
            MovieUpdateDto movie = new()
            {
                Title = "Xyz 2",
                Year = 2026,
                Duration = 99,
                Genres = ["qwerty"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 10000
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }

        [Fact]
        public async Task TestPutMovieFailDocumentaryTooBigBudget()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/movies/99";
            MovieUpdateDto movie = new()
            {
                Title = "Xyz 3",
                Year = 2026,
                Duration = 99,
                Genres = ["documentary"],
                Country = "Sweden",
                Synopsis = "Bla bla bla...",
                Language = "Swedish",
                Budget = 1000001
            };
            var content = new StringContent(JsonSerializer.Serialize(movie));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }

        [Theory]
        [InlineData(44, 1999, null, "Swedish")]
        [InlineData(44, 2003, "Sweden", "Swedish")]
        public async Task TestPatchMovie(int id, int? year, string? country, string? language)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"/api/v2/movies/{id}";
            List<string> ops = [];
            if (year != null)
            {
                ops.Add($@"{{ ""op"": ""replace"", ""path"": ""/year"", ""value"": {year} }}");
            }
            if (country != null)
            {
                ops.Add($@"{{ ""op"": ""replace"", ""path"": ""/country"", ""value"": {JsonSerializer.Serialize(country)} }}");
            }
            if (language != null)
            {
                ops.Add($@"{{ ""op"": ""replace"", ""path"": ""/language"", ""value"": {JsonSerializer.Serialize(language)} }}");
            }
            var content = new StringContent($"[{string.Join(",", ops)}]");
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json-patch+json");

            var response = await client.PatchAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? m = movieContext.Movie.AsNoTracking()
                .Include(m => m.Details)
                .Include(m => m.Genres)
                .Include(m => m.Country)
                .FirstOrDefault(m => m.Id == id);
            Assert.NotNull(m);
            if (year != null)
            {
                Assert.Equal(year, m.Year);
            }
            if (country != null)
            {
                Assert.Equal(country, m.Country?.CountryName);
            }
            if (language != null)
            {
                Assert.Equal(language, m.Details?.Language);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(11)]
        [InlineData(111)]
        public async Task TestDeleteMovie(int id)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"/api/v2/movies/{id}";

            var response = await client.DeleteAsync(url, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? m = movieContext.Movie.Find(id);
            Assert.Null(m);
        }
    }

    public class TokenDto
    {
        public string? Token { get; set; }
    }
}
