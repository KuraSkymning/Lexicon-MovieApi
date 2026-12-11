using Microsoft.AspNetCore.Http;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<ActorDto> actors, int total)> GetFiltered(
            int page, int pageSize, string? orderBy, PersonFilter filter)
        {
            var (result, total) = await _unitOfWork.Actors.GetFilteredAsync(
                page, pageSize, orderBy, filter);

            return (actors: result.Select(a => new ActorDto()
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }), total);
        }

        public async Task<ActorWithMoviesDto> Get(int id)
        {
            Actor actor = await _unitOfWork.Actors.GetDetailedAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta skådespelare: {id}");

            ActorWithMoviesDto a = new()
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };

            foreach (var movie in actor.Movies)
            {
                MovieActor? ma = await _unitOfWork.MovieActors.GetAsync(movie.Id, actor.Id);
                a.Movies.Add(new MovieWithRoleDto()
                {
                    Role = ma?.Role,
                    Movie = MovieService.MovieToMovieDto(movie)
                });
            }

            return a;
        }

        public async Task<ActorDto> Add(ActorCreateDto actor)
        {
            Actor a = new()
            {
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };

            _unitOfWork.Actors.Add(a);

            await _unitOfWork.CompleteAsync();

            return new ActorDto()
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            };
        }

        public async Task Update(int id, ActorUpdateDto actor)
        {
            Actor a = await _unitOfWork.Actors.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta skådespelare: {id}");

            a.Name = actor.Name;
            a.BirthYear = actor.BirthYear;

            _unitOfWork.Actors.Update(a);

            await _unitOfWork.CompleteAsync();
        }

        public async Task Remove(int id)
        {
            Actor actor = await _unitOfWork.Actors.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta skådespelare: {id}");

            _unitOfWork.Actors.Remove(actor);

            await _unitOfWork.CompleteAsync();
        }

        public async Task AddMovieActor(int movieId, int actorId)
        {
            Movie movie = await _unitOfWork.Movies.GetDetailedAsync(movieId) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {movieId}");

            if (movie.Genres.Any(g => g.GenreName == "documentary") &&
                movie.Actors.Count >= 10)
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Denna film är en dokumentär och har redan 10 skådespelare. Det går inte att lägga till fler.");
            }

            Actor actor = await _unitOfWork.Actors.GetAsync(actorId) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta skådespelare: {actorId}");

            if (!movie.Actors.Any(a => a.Id == actorId))
            {
                movie.Actors.Add(actor);
            }
            else
            {
                throw new HttpResponseException(StatusCodes.Status400BadRequest,
                    $"Skådespelaren är redan kopplad till filmen");
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task AddMovieActorRole(int movieId, MovieActorCreateDto movieActor)
        {
            if (!await _unitOfWork.Movies.AnyAsync(movieId))
            {
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {movieId}");
            }

            if (!await _unitOfWork.Actors.AnyAsync(movieActor.ActorId))
            {
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta skådespelare: {movieActor.ActorId}");
            }

            MovieActor? ma = await _unitOfWork.MovieActors.GetAsync(movieId, movieActor.ActorId);
            if (ma == null)
            {
                ma = new MovieActor()
                {
                    MovieId = (int)movieId,
                    ActorId = movieActor.ActorId
                };
                _unitOfWork.MovieActors.Add(ma);
            }
            ma.Role = movieActor.Role;

            await _unitOfWork.CompleteAsync();
        }
    }
}
