using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Models;

namespace MovieApi.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly MovieContext _context;

        public CountryRepository(MovieContext context)
        {
            _context = context;
        }

        public void Add(Country country)
        {
            _context.Country.Add(country);
        }

        public async Task<Country?> GetAsync(string country)
        {
            return _context.Country.FirstOrDefault(c => c.CountryName == country);
        }
    }
}
