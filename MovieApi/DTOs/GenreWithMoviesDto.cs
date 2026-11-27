namespace MovieApi.DTOs
{
    public class GenreWithMoviesDto
    {
        public string Genre { get; set; } = null!;
        public List<MovieDto> Movies { get; set; } = [];
    }
}
