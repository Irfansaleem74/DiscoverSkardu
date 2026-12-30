using System.ComponentModel.DataAnnotations;

namespace DiscoverSkardu.Models;

public enum ModuleType
{
    Destination = 1,
    Business = 2,
    Culture = 3
}

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public ModuleType ModuleType { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    [StringLength(60)]
    public string IconClass { get; set; } = "bi-compass";

    public ICollection<Destination> Destinations { get; set; } = new List<Destination>();
    public ICollection<Business> Businesses { get; set; } = new List<Business>();
    public ICollection<CulturalExperience> CulturalExperiences { get; set; } = new List<CulturalExperience>();
}
