using Microsoft.EntityFrameworkCore;
using BrevilleGames.Models;
namespace BrevilleGames.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Game> Games => Set<Game>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);
            mb.Entity<Game>().HasIndex(g => g.Title);
        }
    }
}
