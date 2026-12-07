using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> b)
    {
        b.HasData(
            new City { Id = 1, Name = "Rio de Janeiro", CountryId = 1},
            new City { Id = 2, Name = "Varsóvia", CountryId = 2 },
            new City { Id = 3, Name = "Dublin", CountryId = 3 });
        
        b.Property(p => p.Id)
            .HasColumnName("Id");
        
        b.Property(p => p.Name)
            .HasColumnName("Name");
        
        b.Property(p => p.CountryId)
            .HasColumnName("CountryId");
        
    }
}