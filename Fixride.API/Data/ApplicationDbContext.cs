using Fixride.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Fixride.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<AdminUser> AdminUsers { get; set; }
    }
}