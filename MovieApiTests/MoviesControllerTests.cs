using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Controllers;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using System.Net;
using System.Net.Http.Headers;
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
            _factory.CreateDbContext();
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task TestGetMovies()
        {
            string url = "/api/v2/movies";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(MoviesController.DefaultPageSize, body.Count);
            for (int i = 0; i < MoviesController.DefaultPageSize; i++)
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
            string url = $"/api/v2/movies?page={page}&pageSize={size}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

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
            string url = $"/api/v2/movies?genre={genre}&year={year}&country={country}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Count >= 1 && body.Count <= MoviesController.DefaultPageSize);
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
            List<MovieDto>? body = JsonSerializer.Deserialize<List<MovieDto>>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Empty(body);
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
        public async Task TestPostMovie()
        {
            HttpClient client = _factory.CreateClient();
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

            MovieContext movieContext = _factory.CreateDbContext();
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
            HttpClient client = _factory.CreateClient();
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

            MovieContext movieContext = _factory.CreateDbContext();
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
            HttpClient client = _factory.CreateClient();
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
            HttpClient client = _factory.CreateClient();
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
            HttpClient client = _factory.CreateClient();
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
            HttpClient client = _factory.CreateClient();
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
            int movieId = 70;
            HttpClient client = _factory.CreateClient();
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

            MovieContext movieContext = _factory.CreateDbContext();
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
            HttpClient client = _factory.CreateClient();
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
            HttpClient client = _factory.CreateClient();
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
            HttpClient client = _factory.CreateClient();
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

            MovieContext movieContext = _factory.CreateDbContext();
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
            HttpClient client = _factory.CreateClient();
            string url = $"/api/v2/movies/{id}";

            var response = await client.DeleteAsync(url, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateDbContext();
            Movie? m = movieContext.Movie.Find(id);
            Assert.Null(m);
        }
    }
}
