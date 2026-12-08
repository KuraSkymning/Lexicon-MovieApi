using System.ComponentModel.DataAnnotations;

namespace BlazorWebAppMovieApi.Models
{
    public class DirectorDto
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required(ErrorMessage = "Namn måste anges")]
        public required string Name { get; set; }
        [Range(1800, 3000)]
        public int? BirthYear { get; set; }
        public ICollection<MovieDto> Movies { get; set; } = [];
    }
}
