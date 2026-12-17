using Microsoft.AspNetCore.Identity;

namespace MovieCore.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? UserName { get; set; }
    }
}
