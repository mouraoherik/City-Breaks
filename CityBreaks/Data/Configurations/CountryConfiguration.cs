using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> b)
    {
        b.HasData(
            new Country { Id = 1, CountryName = "Brasil", CountryCode = "BR" },
            new Country { Id = 2, CountryName = "Polonia", CountryCode = "PL" },
            new Country { Id = 3, CountryName = "Irlanda", CountryCode = "IE" });
        
        b.Property(p => p.CountryName)
            .HasColumnName("CountryName")
            .HasMaxLength(50);

        b.Property(p => p.CountryCode)
            .HasColumnName("CountryCode");
        
    }
}