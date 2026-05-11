using Microsoft.EntityFrameworkCore;
using Project2.Model;

namespace Project2.Context
{
    public abstract class BaseAppDbContext : DbContext
    {
        protected BaseAppDbContext(DbContextOptions options)
            : base(options)
        {
        }

        public DbSet<Students> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Students>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(x => x.Description)
                      .HasMaxLength(250);
            });
        }
    }
}