using Microsoft.AspNetCore.Identity;

namespace LockheedMartin.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
