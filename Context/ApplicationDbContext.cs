using Microsoft.EntityFrameworkCore;
using Project2.Model;

namespace Project2.Context
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Students> Students { get; set; }

    }
}
