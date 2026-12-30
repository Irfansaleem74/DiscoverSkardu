using DiscoverSkardu.Models;

namespace DiscoverSkardu.ViewModels;

public class DestinationListViewModel
{
    public IEnumerable<Destination> Destinations { get; set; } = Enumerable.Empty<Destination>();
    public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();
    public string? SearchQuery { get; set; }
    public int? SelectedCategoryId { get; set; }
}

public class BusinessListViewModel
{
    public IEnumerable<Business> Businesses { get; set; } = Enumerable.Empty<Business>();
    public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();
    public string? SearchQuery { get; set; }
    public int? SelectedCategoryId { get; set; }
}

public class CultureListViewModel
{
    public IEnumerable<CulturalExperience> Experiences { get; set; } = Enumerable.Empty<CulturalExperience>();
    public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();
    public string? SearchQuery { get; set; }
    public int? SelectedCategoryId { get; set; }
}

public class SearchViewModel
{
    public string? Query { get; set; }
    public string? TypeFilter { get; set; }
    public IEnumerable<Destination> Destinations { get; set; } = Enumerable.Empty<Destination>();
    public IEnumerable<Business> Businesses { get; set; } = Enumerable.Empty<Business>();
    public IEnumerable<CulturalExperience> CulturalExperiences { get; set; } = Enumerable.Empty<CulturalExperience>();

    public int TotalResults =>
        Destinations.Count() + Businesses.Count() + CulturalExperiences.Count();
}
