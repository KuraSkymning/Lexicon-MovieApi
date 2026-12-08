using System.ComponentModel.DataAnnotations;

namespace BlazorWebAppMovieApi.Models
{
    public class MovieDetailDto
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
        public ICollection<string> Genres { get; set; } = [];
        [MaxLength(30)]
        public string? Country { get; set; }
        public DirectorDto? Director { get; set; }
        public string? Synopsis { get; set; }
        [MaxLength(30)]
        public string? Language { get; set; }
        [Range(0, int.MaxValue)]
        public int? Budget { get; set; }
        public ICollection<ReviewDto> Reviews { get; set; } = [];
        public ICollection<ActorWithRoleDto> Actors { get; set; } = [];
    }
}
