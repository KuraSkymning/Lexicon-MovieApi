using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface IGenreRepository
    {
        Task<Genre?> GetAsync(string genre);
        void Add(Genre genre);
    }
}
