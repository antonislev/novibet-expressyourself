using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpressYourself.Infrastructure.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.ToTable("Country");

            builder.HasKey(c => c.TwoLetterCode);
            builder.Property(c => c.TwoLetterCode)
                   .HasConversion(code => code.Value, value => CountryTwoLetterCode.Create(value))
                   .HasMaxLength(2)
                   .IsFixedLength()
                   .IsUnicode(false);

            builder.Property(c => c.ThreeLetterCode)
                   .HasConversion(code => code.Value, value => CountryThreeLetterCode.Create(value))
                   .HasMaxLength(3)
                   .IsFixedLength()
                   .IsUnicode(false)
                   .IsRequired();
            builder.HasIndex(c => c.ThreeLetterCode).IsUnique();

            builder.Property(c => c.CountryName)
                   .HasMaxLength(100)
                   .IsRequired();
            builder.HasIndex(c => c.CountryName).IsUnique();

            builder.Property(c => c.IpLastUpdatedAt)
                   .HasColumnType("datetime(3)");
        }
    }
}