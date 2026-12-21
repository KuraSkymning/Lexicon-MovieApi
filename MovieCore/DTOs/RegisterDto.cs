namespace MovieApi.DTOs
{
    public class RegisterDto
    {
        /// <summary>Användarnamn</summary>
        public required string Username { get; set; }
        /// <summary>Lösenord</summary>
        public required string Password { get; set; }
        /// <summary>Fullständigt namn</summary>
        public string? FullName { get; set; }
        /// <summary>E-postadress</summary>
        public string? Email { get; set; }
    }
}
