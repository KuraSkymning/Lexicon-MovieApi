namespace MovieApi.DomainContracts
{
    public interface IUnitOfWork
    {
        IMovieRepository Movies { get; }
        IActorRepository Actors { get; }
        IMovieActorRepository MovieActors { get; }
        IDirectorRepository Directors { get; }
        IReviewRepository Reviews { get; }
        ICountryRepository Countries { get; }
        IGenreRepository Genres { get; }
        IReportRepository Reports { get; }
        Task CompleteAsync();
    }
}
