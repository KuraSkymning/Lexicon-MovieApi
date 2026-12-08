using MovieApi.DTOs;

namespace MovieApi.ServiceContracts
{
    public interface IDirectorService
    {
        Task<(IEnumerable<DirectorDto> directors, int total)> GetFiltered(
            int page, int pageSize, string? name,int? birthYear);
        Task<DirectorDto> Get(int id);
        Task<DirectorDto> Add(DirectorCreateDto director);
        Task AddMovieDirector(int movieId, int directorId);
        Task Update(int id, DirectorUpdateDto director);
        Task Remove(int id);
    }
}
