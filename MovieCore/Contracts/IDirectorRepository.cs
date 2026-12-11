using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IDirectorRepository
    {
        Task<(IEnumerable<Director> directors, int total)> GetFilteredAsync(
            int page, int pageSize, string? orderBy, PersonFilter filter);
        Task<Director?> GetAsync(int id);
        void Add(Director director);
        void Update(Director director);
        void Remove(Director director);
    }
}
