using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using Microsoft.EntityFrameworkCore;


namespace ExpressYourself.Infrastructure.Context
{
    public class ExpressYourselfDbContext :DbContext
    {
        public ExpressYourselfDbContext(DbContextOptions<ExpressYourselfDbContext> options)
            :base(options)
        { 
        }
        public DbSet<Country> Countries => Set<Country>();
        public DbSet<Ip> IpAddresses => Set<Ip>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("Country");

                entity.HasKey(c => c.TwoLetterCode);

                entity.Property(c => c.TwoLetterCode)
                      .HasConversion(
                            code => code.Value,
                            value => CountryTwoLetterCode.Create(value)) //This was the way to extract the value of this Object because it wasn't classic string value
                            .HasMaxLength(2);

                entity.Property(c => c.ThreeLetterCode)
                               .HasConversion(
                               code => code.Value,
                               value => CountryThreeLetterCode.Create(value))
                               .HasMaxLength(3);

                entity.HasIndex(c => c.ThreeLetterCode)
                    .IsUnique();

                entity.Property(c => c.CountryName)
                    .HasColumnName("CountryName")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(c => c.CountryName)
                    .IsUnique();

                entity.Property(c => c.IpLastUpdatedAt)
                    .HasColumnName("LastUpdatedAt")
                    .HasColumnType("datetime2(3)")
                    .HasDefaultValueSql("SYSDATETIME()");
            });

            modelBuilder.Entity<Ip>(entity =>
            {
                entity.ToTable("IpAddress");

                entity.HasKey(i => new
                {
                    i.CountryTwoLetterCode,
                    i.Address
                });

                entity.Property(i => i.CountryTwoLetterCode)
                           .HasColumnName("TwoLetterCode")
                           .HasConversion(
                             code => code.HasValue ? code.Value.Value : null,
                             value => value == null ? null : CountryTwoLetterCode.Create(value)) 
                           .HasMaxLength(2);

                entity.Property(i => i.Address)
                    .HasColumnName("IpAddress")
                    .HasMaxLength(15)
                    .IsRequired();

                entity.HasOne<Country>()
                      .WithMany()
                      .HasForeignKey(i => i.CountryTwoLetterCode)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
