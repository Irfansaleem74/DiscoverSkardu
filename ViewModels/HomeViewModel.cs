using DiscoverSkardu.Models;

namespace DiscoverSkardu.ViewModels;

public class HomeViewModel
{
    public IEnumerable<Destination> FeaturedDestinations { get; set; } = Enumerable.Empty<Destination>();
    public IEnumerable<CulturalExperience> CulturalHighlights { get; set; } = Enumerable.Empty<CulturalExperience>();
    public IEnumerable<Business> FeaturedBusinesses { get; set; } = Enumerable.Empty<Business>();
    public IEnumerable<Category> DestinationCategories { get; set; } = Enumerable.Empty<Category>();
    public int TotalDestinations { get; set; }
    public int TotalBusinesses { get; set; }
    public int TotalExperiences { get; set; }
}
