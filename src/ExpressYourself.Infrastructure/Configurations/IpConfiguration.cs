using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpressYourself.Infrastructure.Configurations
{
    public class IpConfiguration : IEntityTypeConfiguration<Ip>
    {
        public void Configure(EntityTypeBuilder<Ip> builder)
        {
            builder.ToTable("IpAddress");

            builder.HasKey(i => i.Address);
            builder.Property(i => i.Address)
                   .HasMaxLength(15)
                   .IsUnicode(false);

            builder.Property(i => i.CountryTwoLetterCode)
                   .HasConversion(
                       code => code!.Value.Value,
                       value => CountryTwoLetterCode.Create(value))
                   .HasMaxLength(2)
                   .IsFixedLength()
                   .IsUnicode(false);

            builder.HasOne<Country>()
                   .WithMany()
                   .HasForeignKey(i => i.CountryTwoLetterCode)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(i => i.LastUpdatedAt)
                   .HasColumnType("datetime2(3)")
                   .IsRequired();

        }
    }
}