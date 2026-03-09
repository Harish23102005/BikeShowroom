using Microsoft.EntityFrameworkCore;
using BikeShowroom.Models;
namespace BikeShowroom
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bike> Bikes { get; set; }
        public DbSet<Service> Services { get; set; }
    }
}