using BookingSystem.API.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.API.Infraestructure
{
    public class BookingSystemDbContext : IdentityDbContext<ApplicationUser>
    {
        public BookingSystemDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
        {
            
        }
    }
}
