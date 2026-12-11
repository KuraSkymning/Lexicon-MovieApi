using Microsoft.AspNetCore.Http;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;

namespace MovieApi.Services
{
    public class DirectorService : IDirectorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DirectorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<DirectorDto> directors, int total)> GetFiltered(
            int page, int pageSize, string? orderBy, PersonFilter filter)
        {
            var (result, total) = await _unitOfWork.Directors.GetFilteredAsync(
                page, pageSize, orderBy, filter);

            return (result.Select(a => new DirectorDto()
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear,
                Movies = a.Movies.Select(m => new MovieDto()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Duration = m.Duration,
                    Genres = [.. m.Genres.Select(g => g.GenreName)],
                    Country = m.Country?.CountryName,
                }).ToList()
            }), total);
        }

        public async Task<DirectorDto> Get(int id)
        {
            Director director = await _unitOfWork.Directors.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta regissör: {id}");

            return new DirectorDto()
            {
                Id = director.Id,
                Name = director.Name,
                BirthYear = director.BirthYear,
                Movies = director.Movies.Select(m => new MovieDto()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Duration = m.Duration,
                    Genres = [.. m.Genres.Select(g => g.GenreName)],
                    Country = m.Country?.CountryName,
                }).ToList()
            };
        }

        public async Task<DirectorDto> Add(DirectorCreateDto director)
        {
            Director d = new()
            {
                Name = director.Name,
                BirthYear = director.BirthYear
            };

            _unitOfWork.Directors.Add(d);

            await _unitOfWork.CompleteAsync();

            return new DirectorDto()
            {
                Id = d.Id,
                Name = d.Name,
                BirthYear = d.BirthYear
            };
        }

        public async Task AddMovieDirector(int movieId, int directorId)
        {
            Movie movie = await _unitOfWork.Movies.GetDetailedAsync((int)movieId) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta film: {movieId}");

            Director director = await _unitOfWork.Directors.GetAsync(directorId) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta regissör: {directorId}");

            if (movie.Director == null || movie.Director.Id != directorId)
            {
                movie.Director = director;
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task Update(int id, DirectorUpdateDto director)
        {
            Director d = new()
            {
                Id = id,
                Name = director.Name,
                BirthYear = director.BirthYear
            };

            _unitOfWork.Directors.Update(d);

            await _unitOfWork.CompleteAsync();
        }

        public async Task Remove(int id)
        {
            Director director = await _unitOfWork.Directors.GetAsync(id) ??
                throw new HttpResponseException(StatusCodes.Status404NotFound,
                    $"Kan inte hitta regissör: {id}");

            _unitOfWork.Directors.Remove(director);

            await _unitOfWork.CompleteAsync();
        }
    }
}
