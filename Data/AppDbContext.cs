using Microsoft.EntityFrameworkCore;
using Project_Faintz_Backend.Models;

namespace Project_Faintz_Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}