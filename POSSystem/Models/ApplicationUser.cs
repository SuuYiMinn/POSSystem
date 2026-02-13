using Microsoft.AspNetCore.Identity;

namespace POSSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
