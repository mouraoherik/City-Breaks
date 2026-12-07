using CityBreaks.Data;
using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Services;

public class CityService : ICityService
{
    private readonly CityBreaksContext _context;
    
    public CityService(CityBreaksContext dbContext)
    => _context = dbContext;
    
    public async Task<List<City>> GetAllASync()
    {
        return await _context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties)
            .ToListAsync();
    }

    public async Task<City?> GetByNameAsync(string name)
        => await _context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties
                .OrderBy(p => p.Name))
            .FirstOrDefaultAsync(c => EF.Functions.Collate(c.Name, "NOCASE") == name);
}