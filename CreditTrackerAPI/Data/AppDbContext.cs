using Microsoft.EntityFrameworkCore;
using CreditTrackerAPI.Models;

namespace CreditTrackerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Credit> Credits { get; set; }
    }
}