using Microsoft.AspNetCore.Identity;

namespace BookingSystem.API.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; } = true;
    }
}
