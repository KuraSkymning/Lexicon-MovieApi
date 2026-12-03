namespace MovieApi.ServiceContracts
{
    public interface IServiceManager
    {
        IActorService ActorService { get; }
        IDirectorService DirectorService { get; }
        IMovieService MovieService { get; }
        IReportService ReportService { get; }
        IReviewService ReviewService { get; }
    }
}
