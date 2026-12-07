using CityBreaks.Data;
using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Services;

public class PropertyService : IPropertyService
{
    private readonly CityBreaksContext _context;
    
    public PropertyService(CityBreaksContext dbContext) => _context = dbContext;

    public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice,string cityName,string propertyName)
    {
        IQueryable<Property> query = _context.Properties
            .Include(p => p.City);

        if (minPrice.HasValue)
          query = query.Where(p => p.PricePerNight >= minPrice);
        if (maxPrice.HasValue)
            query = query.Where(p => p.PricePerNight <= maxPrice);
        if (!string.IsNullOrWhiteSpace(cityName))
            query = query.Where(p => EF.Functions.Like(
                p.City!.Name, $"%{cityName}%"));
        if (!string.IsNullOrWhiteSpace(propertyName))
            query = query.Where(p => EF.Functions.Like(
                p.Name,$"{propertyName}%"));
        
        return await query.OrderBy(p => p.Name).ToListAsync();
        
    }
    
}