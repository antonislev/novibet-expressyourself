using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExpressYourself.Infrastructure.Context
{
    public class AppDbContext : IDesignTimeDbContextFactory<ExpressYourselfDbContext>
    {
        public ExpressYourselfDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<ExpressYourselfDbContext>()
                .UseSqlServer(DBconnection.ConnectionString)
                .Options;

            return new ExpressYourselfDbContext(options);
        }
    }
}
