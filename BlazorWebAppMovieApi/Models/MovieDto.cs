namespace BlazorWebAppMovieApi.Models
{
    public class MovieDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int Year { get; set; }
        public int? Duration { get; set; }
        public ICollection<string> Genres { get; set; } = [];
        public string? Country { get; set; }
    }
}
