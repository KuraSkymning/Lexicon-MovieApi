namespace BlazorWebAppMovieApi.Models
{
    public record PagedResultDto<T>
    {
        public required List<T> Data { get; init; }
        public required PagedResultMeta Meta { get; init; }
    }

    public record PagedResultMeta
    {
        public int TotalItems { get; init; }
        public int CurrentPage { get; init; }
        public int TotalPages { get; init; }
        public int PageSize { get; init; }
    }
}
