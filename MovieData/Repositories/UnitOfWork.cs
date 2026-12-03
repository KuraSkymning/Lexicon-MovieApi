using MovieApi.Data;
using MovieApi.DomainContracts;

namespace MovieApi.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieContext _context;
        private IMovieRepository? _movieRepository;
        private IActorRepository? _actorRepository;
        private IMovieActorRepository? _movieActorRepository;
        private IDirectorRepository? _directorRepository;
        private IReviewRepository? _reviewRepository;
        private ICountryRepository? _countryRepository;
        private IGenreRepository? _genreRepository;
        private IReportRepository? _reportRepository;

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

        public IActorRepository Actors
        {
            get
            {
                _actorRepository ??= new ActorRepository(_context);
                return _actorRepository;
            }
        }

        public IMovieActorRepository MovieActors
        {
            get
            {
                _movieActorRepository ??= new MovieActorRepository(_context);
                return _movieActorRepository;
            }
        }

        public IDirectorRepository Directors
        {
            get
            {
                _directorRepository ??= new DirectorRepository(_context);
                return _directorRepository;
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

        public IReportRepository Reports
        {
            get
            {
                _reportRepository ??= new ReportRepository(_context);
                return _reportRepository;
            }
        }

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
