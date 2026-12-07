using CityBreaks.Models;

namespace CityBreaks.Services;

public interface ICityService
{
    Task<List<City>> GetAllASync();

    Task<City?> GetByNameAsync(string name);
}