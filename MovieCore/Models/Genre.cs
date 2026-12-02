using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class Genre
    {
        public int Id { get; set; }
        [MaxLength(30)]
        [Required(ErrorMessage = "Genrenamn måste anges")]
        public required string GenreName { get; set; }
        public ICollection<Movie> Movies { get; set; } = [];
    }
}
