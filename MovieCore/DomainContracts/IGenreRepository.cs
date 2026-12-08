using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IGenreRepository
    {
        Task<Genre?> GetAsync(string genre);
        Task<IEnumerable<Genre>> GetAllAsync();
        void Add(Genre genre);
    }
}
