using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class Director
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required(ErrorMessage = "Namn måste anges")]
        public required string Name { get; set; }
        [Range(1800, 3000)]
        public int? BirthYear { get; set; }
        public ICollection<Movie> Movies { get; set; } = [];
    }
}
