using CityBreaks.Models;

namespace CityBreaks.ViewModels;

public class PropertyFilterViewModel
{
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? CityName { get; set; }
    public string? PropertyName { get; set; }

    public List<Property> Result { get; set; } = new();
}