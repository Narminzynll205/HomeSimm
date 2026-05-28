using Microsoft.AspNetCore.Identity;

namespace HomeSim.Models
{
    public class AppUser :IdentityUser
    {
        public string Name { get; set; }

    public string ImageUrl { get; set; }
    
    }
}
