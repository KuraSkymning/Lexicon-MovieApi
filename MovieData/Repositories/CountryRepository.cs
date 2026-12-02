using MovieApi.Data;
using MovieApi.Models;
using MovieApi.DomainContracts;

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
