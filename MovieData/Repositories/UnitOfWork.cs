using MovieApi.Data;
using MovieApi.DomainContracts;

namespace MovieApi.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieContext _context;
        private IMovieRepository? _movieRepository;
        private IReviewRepository? _reviewRepository;
        private IActorRepository? _actorRepository;
        private ICountryRepository? _countryRepository;
        private IGenreRepository? _genreRepository;

        public UnitOfWork(MovieContext context)
        {
            _context = context;
        }

        public IMovieRepository Movies
        {
            get
            {
                _movieRepository ??= new MovieRepository(_context);
                return _movieRepository;
            }
        }

        public IReviewRepository Reviews
        {
            get
            {
                _reviewRepository ??= new ReviewRepository(_context);
                return _reviewRepository;
            }
        }

        public IActorRepository Actors
        {
            get
            {
                _actorRepository ??= new ActorRepository(_context);
                return _actorRepository;
            }
        }

        public ICountryRepository Countries
        {
            get
            {
                _countryRepository ??= new CountryRepository(_context);
                return _countryRepository;
            }
        }

        public IGenreRepository Genres
        {
            get
            {
                _genreRepository ??= new GenreRepository(_context);
                return _genreRepository;
            }
        }

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
