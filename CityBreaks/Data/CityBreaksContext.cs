using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Data;

public class CityBreaksContext : DbContext
{
    public CityBreaksContext(DbContextOptions<CityBreaksContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.ApplyConfigurationsFromAssembly(typeof(CityBreaksContext).Assembly); 
    }
    public DbSet<Country> Countries { get; set; }
    
    public DbSet<City> Cities { get; set; }
    
    public DbSet<Property> Properties { get; set; }
}