using Microsoft.AspNetCore.Identity;

namespace BywayProject.Models
{
    public class ApplicationUser  : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DisplayName => $"{FirstName} {LastName}";
    }
}
