namespace MovieApi.DTOs
{
    public class LoginDto
    {
        /// <summary>Användarnamn</summary>
        public required string Username { get; set; }
        /// <summary>Lösenord</summary>
        public required string Password { get; set; }
    }
}
