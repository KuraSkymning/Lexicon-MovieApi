using MovieApi.Models;

namespace MovieApi.DomainContracts
{
    public interface ICountryRepository
    {
        Task<Country?> GetAsync(string country);
        void Add(Country country);
    }
}
