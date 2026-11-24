using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models
{
    public class Genre
    {
        public int Id { get; set; }
        [MaxLength(30)]
        [Required(ErrorMessage = "Genretitel måste anges")]
        public required string Title { get; set; }
    }
}
