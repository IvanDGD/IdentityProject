using Microsoft.AspNetCore.Identity;

namespace IdentityProject.Models
{
    public class User : IdentityUser
    {
        public int Year { get; set; }
    }
}
