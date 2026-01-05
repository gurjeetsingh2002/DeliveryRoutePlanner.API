using DeliveryRoutePlanner.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryRoutePlanner.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Location> Locations { get; set; }
    }
}
