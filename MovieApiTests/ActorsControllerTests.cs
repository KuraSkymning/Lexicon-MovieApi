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
    public class ActorsControllerReadOnlyTests : IClassFixture<MovieApiApplicationFactory>
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly HttpClient _client;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ActorsControllerReadOnlyTests(MovieApiApplicationFactory factory)
        {
            _factory = factory;
            _factory.CreateMovieContext();
            _client = _factory.CreateClient();
        }

        [Theory]
        [InlineData(3)]
        [InlineData(333)]
        public async Task TestGetActor(int id)
        {
            string url = $"/api/v2/actors/{id}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ActorDto? body = JsonSerializer.Deserialize<ActorDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(id, body.Id);
        }

        [Theory]
        [InlineData(3333)]
        public async Task TestGetActorUnknown(int id)
        {
            string url = $"/api/v2/actors/{id}";

            var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(body);
            Assert.True(body.Detail?.Length > 0);
            Assert.Equal((int)response.StatusCode, body.Status);
        }
    }

    public class ActorsControllerTests : IClassFixture<MovieApiApplicationFactory>, IAsyncLifetime
    {
        private readonly MovieApiApplicationFactory _factory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ActorsControllerTests(MovieApiApplicationFactory factory)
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
        public async Task TestPostActor()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/actors";
            ActorCreateDto actor = new()
            {
                Name = "Abc Def",
                BirthYear = 2000
            };
            var content = new StringContent(JsonSerializer.Serialize(actor));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ActorDto? body = JsonSerializer.Deserialize<ActorDto>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(actor.Name, body.Name);
            Assert.Equal(actor.BirthYear, body.BirthYear);

            MovieContext movieContext = _factory.CreateMovieContext();
            Actor? a = movieContext.Actor.AsNoTracking()
                .FirstOrDefault(m => m.Id == body.Id);
            Assert.NotNull(a);
            Assert.Equal(actor.Name, a.Name);
            Assert.Equal(actor.BirthYear, a.BirthYear);
        }

        [Fact]
        public async Task TestPutActor()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = "/api/v2/actors/111";
            ActorUpdateDto actor = new()
            {
                Name = "Abc Def",
                BirthYear = 2000
            };
            var content = new StringContent(JsonSerializer.Serialize(actor));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Actor? a = movieContext.Actor.AsNoTracking()
                .FirstOrDefault(m => m.Id == 111);
            Assert.NotNull(a);
            Assert.Equal(actor.Name, a.Name);
            Assert.Equal(actor.BirthYear, a.BirthYear);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(11)]
        [InlineData(111)]
        public async Task TestDeleteActor(int id)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"/api/v2/actors/{id}";

            var response = await client.DeleteAsync(url, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Actor? m = movieContext.Actor.Find(id);
            Assert.Null(m);
        }

        [Theory]
        [InlineData(1, 100)]
        [InlineData(50, 50)]
        [InlineData(100, 1)]
        public async Task TestPostMovieActor(int movieId, int actorId)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"api/v2/movies/{movieId}/actors/{actorId}";
            var content = new StringContent("");
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Actors)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.NotNull(movie.Actors.SingleOrDefault(a => a.Id == actorId));

            MovieActor? ma = movieContext.MovieActor.AsNoTracking()
                .FirstOrDefault(ma => ma.MovieId == movieId && ma.ActorId == actorId);
            Assert.NotNull(ma);
        }

        [Theory]
        [InlineData(1, 100)]
        [InlineData(50, 50)]
        [InlineData(100, 1)]
        public async Task TestPostMovieActorTwice(int movieId, int actorId)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"api/v2/movies/{movieId}/actors/{actorId}";
            var content = new StringContent("");
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            await client.PostAsync(url, content, TestContext.Current.CancellationToken);
            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response!.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(body.Status, (int)response.StatusCode);
        }

        [Fact]
        public async Task TestPostMovieActorDocumentaryTooMany()
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int movieId = 251;
            var content = new StringContent("");
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            for (int aId = 1; aId <= 10; aId++)
            {
                string lurl = $"api/v2/movies/{movieId}/actors/{aId}";
                await client.PostAsync(lurl, content, TestContext.Current.CancellationToken);
            }

            int actorId = 11;
            string url = $"api/v2/movies/{movieId}/actors/{actorId}";
            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            var s = await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken);
            ProblemDetails? body = JsonSerializer.Deserialize<ProblemDetails>(s, _jsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(body);
            Assert.Equal(body.Status, (int)response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Actors)
                .Include(m => m.Genres)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.Equal(10, movie.Actors.Count);
            Assert.Contains(movie.Genres, g => g.GenreName == "documentary");
        }

        [Theory]
        [InlineData(1, 100, "Abc")]
        [InlineData(100, 1, "Xyz")]
        public async Task TestPostMovieActorRole(int movieId, int actorId, string role)
        {
            string token = await LoginAdmin();
            HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string url = $"api/v2/movies/{movieId}/actors";
            MovieActorCreateDto actor = new()
            {
                ActorId = actorId,
                Role = role
            };
            var content = new StringContent(JsonSerializer.Serialize(actor));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            MovieContext movieContext = _factory.CreateMovieContext();
            Movie? movie = movieContext.Movie.AsNoTracking()
                .Include(m => m.Actors)
                .FirstOrDefault(m => m.Id == movieId);
            Assert.NotNull(movie);
            Assert.NotNull(movie.Actors.SingleOrDefault(a => a.Id == actorId));

            MovieActor? ma = movieContext.MovieActor.AsNoTracking()
                .FirstOrDefault(ma => ma.MovieId == movieId && ma.ActorId == actorId);
            Assert.NotNull(ma);
            Assert.Equal(role, ma.Role);
        }
    }
}
