using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Repositories;
using MovieApi.ServiceContracts;
using MovieApi.Services;

namespace MovieApiTests
{
    public class MovieServiceTests

    {
        private readonly IMovieService _service;

        public MovieServiceTests()
        {
            SqliteConnection connection = new("Data Source=:memory:");
            connection.Open();

            DbContextOptions<MovieContext> options =
                new DbContextOptionsBuilder<MovieContext>().UseSqlite(connection).Options;

            MovieContext movieContext = new(options);
            movieContext.Database.EnsureCreated();

            _service = new MovieService(new UnitOfWork(movieContext));
        }

        [Fact]
        public async Task TestAddMovie()
        {
            MovieCreateDto movie = new()
            {
                Title = "Abc",
                Year = 2019,
                Duration = 90,
                Genres = ["action", "drama"],
                Country = "Sweden"
            };

            MovieDto dto = await _service.Add(movie);

            MovieDto result = await _service.Get(dto.Id);
            Assert.Equal(movie.Title, result.Title);
            Assert.Equal(movie.Year, result.Year);
            Assert.Equal(movie.Duration, result.Duration);
            Assert.Equal(movie.Genres, result.Genres);
            Assert.Equal(movie.Country, result.Country);
        }

        [Fact]
        public async Task TestUpdateMovie()
        {
            int movieId = 1;
            MovieUpdateDto movie = new()
            {
                Title = "Abc",
                Year = 2019,
                Duration = 90,
                Genres = ["action", "drama"],
                Country = "Sweden"
            };

            await _service.Update(movieId, movie);

            MovieDto result = await _service.Get(movieId);
            Assert.Equal(movie.Title, result.Title);
            Assert.Equal(movie.Year, result.Year);
            Assert.Equal(movie.Duration, result.Duration);
            Assert.Equal(movie.Genres, result.Genres.Order());
            Assert.Equal(movie.Country, result.Country);
        }

        [Fact]
        public async Task TestDeleteMovie()
        {
            int movieId = 1;
            await _service.Remove(movieId);

            MovieDto? result = null;
            try
            {
                result = await _service.Get(movieId);
            }
            catch (HttpResponseException)
            {
                Assert.Null(result);
                return;
            }
            Assert.Fail();
        }
    }
}
