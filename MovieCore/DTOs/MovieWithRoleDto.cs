namespace MovieApi.DTOs
{
    public class MovieWithRoleDto
    {
        public MovieDto Movie { get; set; } = null!;
        public string? Role { get; set; }
    }
}
