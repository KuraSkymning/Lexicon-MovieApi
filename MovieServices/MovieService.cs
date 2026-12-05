using Microsoft.AspNetCore.Http;
using MovieApi.DomainContracts;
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

        public Task<(IEnumerable<Movie> movies, int total)> GetFilteredAsync(
            int page,
            int pageSize,
            string? genre,
            int? year,
            string? country,
            string? director,
            string? actor,
            string? language)
        {
            return _unitOfWork.Movies.GetFilteredAsync(page, pageSize, genre, year, country,
                director, actor, language);
        }

        public async Task<Movie?> MustGetAsync(int id)
        {
            return await _unitOfWork.Movies.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {id}");
        }

        public async Task<Movie?> MustGetDetailedAsync(int id)
        {
            return await _unitOfWork.Movies.GetDetailedAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {id}");
        }

        public Task<bool> AnyAsync(int id)
        {
            return _unitOfWork.Movies.AnyAsync(id);
        }

        public void Add(Movie movie)
        {
            _unitOfWork.Movies.Add(movie);
        }

        public void Update(Movie movie)
        {
            _unitOfWork.Movies.Update(movie);
        }

        public void Remove(Movie movie)
        {
            _unitOfWork.Movies.Remove(movie);
        }

        public async Task<Genre?> GetGenreAsync(string genre)
        {
            return await _unitOfWork.Genres.GetAsync(genre);
        }

        public async Task<Country?> GetCountryAsync(string country)
        {
            return await _unitOfWork.Countries.GetAsync(country);
        }

        public void AddCountry(Country country)
        {
            _unitOfWork.Countries.Add(country);
        }

        public Task<MovieActor?> GetMovieActorAsync(int movieId, int actorId)
        {
            return _unitOfWork.MovieActors.GetAsync(movieId, actorId);
        }

        public void AddMovieActor(MovieActor movieActor)
        {
            _unitOfWork.MovieActors.Add(movieActor);
        }

        public async Task CompleteAsync()
        {
            await _unitOfWork.CompleteAsync();
        }
    }
}
