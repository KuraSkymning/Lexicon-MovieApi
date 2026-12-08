using System.ComponentModel.DataAnnotations;

namespace BlazorWebAppMovieApi.Models
{
    public class ReviewDto
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required(ErrorMessage = "Recensentens namn måste anges")]
        public required string ReviewerName { get; set; }
        public string? Comment { get; set; }
        [Range(1, 5)]
        [Required(ErrorMessage = "Bedömning måste vara mellan 1 och 5")]
        public int Rating { get; set; }
        public int MovieId { get; set; }
    }
}
