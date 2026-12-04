using MovieApi.Models;

namespace MovieApi.ServiceContracts
{
    public interface IDirectorService
    {
        Task<(IEnumerable<Director> directors, int total)> GetFilteredAsync(int page, int pageSize, int? birthYear);
        Task<Director?> MustGetAsync(int id);
        void Add(Director director);
        void Update(Director director);
        void Remove(Director director);
        Task CompleteAsync();
    }
}
