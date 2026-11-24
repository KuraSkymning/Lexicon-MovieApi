using MovieApi.Models;
using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class ActorDto
    {
        [MaxLength(100)]
        [Required(ErrorMessage = "Namn måste anges")]
        public required string Name { get; set; }
        [Range(1800, 3000)]
        public int? BirthYear { get; set; }
        public ICollection<Movie> Movies { get; set; } = [];
    }
}
