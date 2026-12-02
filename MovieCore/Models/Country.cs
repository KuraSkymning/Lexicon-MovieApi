using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class Country
    {
        public int Id { get; set; }
        [MaxLength(30)]
        [Required(ErrorMessage = "Landsnamn måste anges")]
        public required string CountryName { get; set; }
        public ICollection<Movie> Movies { get; set; } = [];
    }
}
