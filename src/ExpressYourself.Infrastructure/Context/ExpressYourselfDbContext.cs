using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Context
{
    public class ExpressYourselfDbContext : DbContext
    {
        public ExpressYourselfDbContext(DbContextOptions<ExpressYourselfDbContext> options) : base(options) { }

        public DbSet<Country> Countries => Set<Country>();
        public DbSet<Ip> IpAddresses => Set<Ip>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExpressYourselfDbContext).Assembly);
        }
    }
}