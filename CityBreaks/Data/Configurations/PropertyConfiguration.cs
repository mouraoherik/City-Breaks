using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> b)
    {
        b.HasData(
            new Property { Id = 1, Name = "Copacabana Palace", CityId = 1, PricePerNight = 2349.99m },
            new Property { Id = 2, Name = "Bristol Hotel", CityId = 2, PricePerNight = 1022.43m },
            new Property { Id = 3, Name = "The Merrion Hotel", CityId = 3, PricePerNight = 2498.33m });
        
        b.Property(p => p.Name)
            .HasColumnName("Name")
            .HasMaxLength(50);
        
        b.Property(p => p.CityId)
            .HasColumnName("CityId");
        

        b.Property(p => p.PricePerNight)
            .HasPrecision(10,2)
            .HasColumnName("PricePerNight");

        b.HasQueryFilter(p => p.DeletedAt == null);

    }
}