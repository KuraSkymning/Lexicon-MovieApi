using MovieApi.Models;
using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class MovieUpdateDto
    {
        [MaxLength(255)]
        [Required(ErrorMessage = "Titel måste anges")]
        public required string Title { get; set; }
        [Range(1800, 3000)]
        [Required(ErrorMessage = "År måste anges")]
        public int Year { get; set; }
        [Range(1, 2000)]
        public int? Duration { get; set; }
        public ICollection<string> Genres { get; set; } = [];
        [MaxLength(30)]
        public string? Country { get; set; }
        public string? Synopsis { get; set; }
        [MaxLength(30)]
        public string? Language { get; set; }
        [Range(0, int.MaxValue)]
        public int? Budget { get; set; }
    }
}
