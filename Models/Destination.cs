using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DiscoverSkardu.Models;

public class Destination
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(140)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [StringLength(280)]
    [Display(Name = "Short Summary")]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Location { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Altitude { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Best Time to Visit")]
    public string BestTimeToVisit { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    [Display(Name = "Visitor Information")]
    public string VisitorInfo { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    [Display(Name = "Travel Tips")]
    public string TravelTips { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = "/images/destinations/shangrila.jpg";

    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }

    [Column(TypeName = "decimal(3,1)")]
    [Range(1.0, 5.0)]
    public decimal Rating { get; set; } = 4.8m;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
