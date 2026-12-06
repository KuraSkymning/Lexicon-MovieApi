using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IDirectorService
    {
        Task<(IEnumerable<DirectorDto> directors, int total)> GetFiltered(int page, int pageSize, int? birthYear);
        Task<DirectorDto> Get(int id);
        Task<DirectorDto> Add(DirectorCreateDto director);
        void AddMovieDirector(int movieId, int directorId);
        void Update(int id, DirectorUpdateDto director);
        void Remove(int id);
    }
}
