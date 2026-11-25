using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class MovieDetails
    {
        public int Id { get; set; }
        public string? Synopsis { get; set; }
        [MaxLength(30)]
        public string? Language { get; set; }
        [Range(0, int.MaxValue)]
        public int? Budget { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; } = default!;
    }
}
