using Microsoft.EntityFrameworkCore;

namespace Project2.Context
{
    public class ApplicationWriteDbContext : BaseAppDbContext
    {
        public ApplicationWriteDbContext(
            DbContextOptions<ApplicationWriteDbContext> options)
            : base(options)
        {
        }
    }
}