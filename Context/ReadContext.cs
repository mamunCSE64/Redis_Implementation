using Microsoft.EntityFrameworkCore;

namespace Project2.Context
{
    public class ApplicationReadDbContext : BaseAppDbContext
    {
        public ApplicationReadDbContext(
            DbContextOptions<ApplicationReadDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        public override int SaveChanges()
        {
            throw new InvalidOperationException("Read context cannot write data.");
        }

        public override Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("Read context cannot write data.");
        }
    }
}