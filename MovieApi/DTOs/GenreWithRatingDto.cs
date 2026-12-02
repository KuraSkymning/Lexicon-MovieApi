namespace MovieApi.DTOs
{
    public class GenreWithRatingDto
    {
        public string Genre { get; set; } = null!;
        public double AverageRating { get; set; }
    }
}
