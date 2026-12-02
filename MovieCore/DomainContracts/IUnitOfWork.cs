namespace MovieApi.DomainContracts
{
    public interface IUnitOfWork
    {
        IMovieRepository Movies { get; }
        IReviewRepository Reviews { get; }
        IActorRepository Actors { get; }
        ICountryRepository Countries { get; }
        IGenreRepository Genres { get; }
        Task CompleteAsync();
    }
}
