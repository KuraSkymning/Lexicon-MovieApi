using Microsoft.AspNetCore.Http;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<MovieDto> movies, int total)> GetFiltered(
            int page, int pageSize, string? title, string? genre, int? year, string? country,
            string? director, string? actor, string? language)
        {
            var (result, total) = await _unitOfWork.Movies.GetFilteredAsync(page, pageSize,
                title, genre, year, country, director, actor, language);

            return (result.Select(m => MovieToMovieDto(m)), total);
        }

        public async Task<MovieDto> Get(int id)
        {
            Movie movie = await _unitOfWork.Movies.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {id}");

            return MovieToMovieDto(movie);
        }

        public async Task<MovieDetailDto> GetDetails(int id)
        {
            Movie movie = await _unitOfWork.Movies.GetDetailedAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {id}");

            List<ActorWithRoleDto> actors = [];

            foreach (Actor actor in movie.Actors)
            {
                MovieActor? movieActor = await _unitOfWork.MovieActors.GetAsync(movie.Id, actor.Id);

                actors.Add(new ActorWithRoleDto
                {
                    Actor = new ActorDto
                    {
                        Id = actor.Id,
                        Name = actor.Name,
                        BirthYear = actor.BirthYear
                    },
                    Role = movieActor?.Role
                });
            }

            return new MovieDetailDto()
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                Genres = [.. movie.Genres.Select(g => g.GenreName)],
                Country = movie.Country?.CountryName,
                Synopsis = movie.Details?.Synopsis,
                Language = movie.Details?.Language,
                Budget = movie.Details?.Budget,
                Director = movie.Director != null ? new DirectorDto()
                {
                    Id = movie.Director.Id,
                    Name = movie.Director.Name,
                    BirthYear = movie.Director.BirthYear,
                } : null,
                Actors = actors,
                Reviews = [.. movie.Reviews.Select(r => new ReviewDto() {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating,
                    MovieId = r.MovieId
                })]
            };
        }

        public async Task<MovieDto> Add(MovieCreateDto movie)
        {
            List<Genre> genres = await GetGenres(movie.Genres);

            Movie m = new()
            {
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                Genres = genres,
                Country = movie.Country != null ?
                    await GetOrAddCountry(movie.Country) : null
            };

            if (movie.Synopsis != null || movie.Language != null || movie.Budget != null)
            {
                m.Details = new MovieDetails()
                {
                    Synopsis = movie.Synopsis,
                    Language = movie.Language,
                    Budget = movie.Budget
                };
            }

            await ValidateMovie(m);

            _unitOfWork.Movies.Add(m);

            await _unitOfWork.CompleteAsync();

            return MovieToMovieDto(m);
        }

        public async Task Update(int id, MovieUpdateDto movie)
        {
            Movie m = await _unitOfWork.Movies.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {id}");

            m.Title = movie.Title;
            m.Year = movie.Year;
            m.Duration = movie.Duration;
            m.Country = movie.Country != null ?
                await GetOrAddCountry(movie.Country) : null;

            var genres = await GetGenres(movie.Genres);

            foreach (Genre genre in m.Genres.ToList())
            {
                if (!genres.Contains(genre))
                {
                    m.Genres.Remove(genre);
                }
            }
            foreach (Genre genre in genres)
            {
                if (!m.Genres.Contains(genre))
                {
                    m.Genres.Add(genre);
                }
            }

            if (movie.Synopsis != null || movie.Language != null || movie.Budget != null)
            {
                m.Details ??= new MovieDetails();
                m.Details.Synopsis = movie.Synopsis;
                m.Details.Language = movie.Language;
                m.Details.Budget = movie.Budget;
            }
            else if (m.Details != null)
            {
                m.Details = null;
            }

            await ValidateMovie(m);

            _unitOfWork.Movies.Update(m);

            await _unitOfWork.CompleteAsync();
        }

        public async Task Remove(int id)
        {
            Movie movie = await _unitOfWork.Movies.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {id}");

            _unitOfWork.Movies.Remove(movie);

            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<string>> GetGenres()
        {
            return (await _unitOfWork.Genres.GetAllAsync()).Select(g => g.GenreName);
        }

        public static MovieDto MovieToMovieDto(Movie movie)
        {
            return new MovieDto()
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                Genres = [.. movie.Genres.Select(g => g.GenreName)],
                Country = movie.Country?.CountryName,
            };
        }

        private async Task<List<Genre>> GetGenres(IEnumerable<string> genreNames)
        {
            genreNames = genreNames.Distinct();

            List<Genre> genres = [];
            foreach (string genre in genreNames)
            {
                Genre? gen = await _unitOfWork.Genres.GetAsync(genre.ToLower()) ??
                    throw new HttpResponseException(StatusCodes.Status400BadRequest,
                        $"Okänd genre: {genre}");

                genres.Add(gen);
            }

            return genres;
        }

        private async Task<Country> GetOrAddCountry(string country)
        {
            Country? result = await _unitOfWork.Countries.GetAsync(country);

            if (result == null)
            {
                result = new Country() { CountryName = country };
                _unitOfWork.Countries.Add(result);
            }

            return result;
        }

        private async Task ValidateMovie(Movie movie)
        {
            if (movie.Genres.Count == 0)
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Filmen saknar genre. Alla filmer måste ha minst 1 genre.");

            }

            if (movie.Genres.Any(g => g.GenreName == "documentary") &&
                movie.Details?.Budget > 1000000)
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Denna film är en dokumentär. Dokumentärar får inte ha en budget på över 1.000.000.");
            }

            if (await _unitOfWork.Movies.AnyAsync(m => m.Title == movie.Title && m.Id != movie.Id))
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Det finns redan en film med denna titel.");
            }
        }
    }
}
