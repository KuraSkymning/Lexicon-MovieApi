using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [MaxLength(255)]
        [Required(ErrorMessage = "Titel måste anges")]
        public required string Title { get; set; }
        [Range(1800, 3000)]
        [Required(ErrorMessage = "År måste anges")]
        public int Year { get; set; }
        [Range(1, 2000)]
        public int? Duration { get; set; }
        public ICollection<Genre> Genres { get; set; } = [];
        public MovieDetails? Details { get; set; }
        public ICollection<Review> Reviews { get; set; } = [];
        public ICollection<Actor> Actors { get; set; } = [];
        public int? DirectorId { get; set; }
        public Director? Director { get; set; }
        public int? CountryId { get; set; }
        public Country? Country { get; set; }
    }
}
