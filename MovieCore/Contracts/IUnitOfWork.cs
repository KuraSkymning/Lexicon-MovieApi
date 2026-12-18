namespace MovieApi.DomainContracts
{
    public interface IUnitOfWork
    {
        IActorRepository Actors { get; }
        ICountryRepository Countries { get; }
        IDirectorRepository Directors { get; }
        IGenreRepository Genres { get; }
        IMovieRepository Movies { get; }
        IMovieActorRepository MovieActors { get; }
        IReportRepository Reports { get; }
        IReviewRepository Reviews { get; }
        Task CompleteAsync();
    }
}
