using CS_PROJ_TEST_NEW.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CS_PROJ_TEST_NEW.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Team> Teams => Set<Team>();

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(x => x.USERNAME)
                .IsUnique();
        }
    }
}
