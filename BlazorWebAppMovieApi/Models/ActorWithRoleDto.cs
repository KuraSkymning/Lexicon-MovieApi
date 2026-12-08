namespace BlazorWebAppMovieApi.Models
{
    public class ActorWithRoleDto
    {
        public ActorDto Actor { get; set; } = null!;
        public string? Role { get; set; }
    }
}
